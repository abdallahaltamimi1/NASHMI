using System.Text;
using Microsoft.Net.Http.Headers;
using System.Collections.Concurrent;
using Newtonsoft.Json;
using Nop.Core;
using Nop.Plugin.Payments.PayPalCommerce.Services.Api;
using Nop.Plugin.Payments.PayPalCommerce.Services.Api.Authentication;
using Nop.Plugin.Payments.PayPalCommerce.Services.Api.Models;
using Nop.Plugin.Payments.PayPalCommerce.Services.Api.Webhooks;

namespace Nop.Plugin.Payments.PayPalCommerce.Services;

/// <summary>
/// Represents the HTTP client to request PayPal API
/// </summary>
public class PayPalCommerceHttpClient
{
    #region Fields

    private readonly HttpClient _httpClient;

    private static readonly ConcurrentDictionary<string, AccessToken> _accessTokens = new();

    #endregion

    #region Ctor

    public PayPalCommerceHttpClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    #endregion

    #region Utilities

    /// <summary>
    /// Get access token
    /// </summary>
    /// <param name="settings">Plugin settings</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the access token
    /// </returns>
    private async Task<string> GetAccessTokenAsync(PayPalCommerceSettings settings)
    {
        if (!PayPalCommerceServiceManager.IsConfigured(settings))
            throw new NopException("Plugin is not configured");

        //no need to request a token if there is already a cached one and it has not expired (lifetime is about 9 hours)
        if (!_accessTokens.TryGetValue(settings.ClientId, out var accessToken) ||
            string.IsNullOrEmpty(accessToken?.Token) ||
            accessToken.IsExpired)
        {
            //get new access token
            accessToken = await RequestAsync<GetAccessTokenRequest, GetAccessTokenResponse>(new()
            {
                ClientId = settings.ClientId,
                Secret = settings.SecretKey,
                GrantType = "client_credentials"
            }, settings);
            if (string.IsNullOrWhiteSpace(accessToken?.Token))
                throw new NopException("PayPal Sandbox did not return an access token.");
            _accessTokens[settings.ClientId] = accessToken;
        }

        return accessToken.Token;
    }

    #endregion

    #region Methods

    internal async Task<bool> VerifySandboxAsync(PayPalCommerceSettings settings, CancellationToken cancellationToken)
    {
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        deadline.CancelAfter(TimeSpan.FromSeconds(20));
        using var request = CreateSandboxMessage(new GetAccessTokenRequest { GrantType = "client_credentials" });
        request.Headers.Add(HeaderNames.Authorization, BasicAuthentication(settings));
        var token = await SendAsync<GetAccessTokenResponse>(_httpClient, request, deadline.Token);
        if (string.IsNullOrWhiteSpace(token?.Token))
            throw new NopException("PayPal Sandbox did not issue an access token.");

        if (!settings.NashmiSandboxOptIn)
            return true;

        using var webhooks = CreateSandboxMessage(new GetWebhooksRequest());
        webhooks.Headers.Add(HeaderNames.Authorization, $"Bearer {token.Token}");
        var registrations = await SendAsync<GetWebhooksResponse>(_httpClient, webhooks, deadline.Token);
        return registrations?.Webhooks?.Any(webhook => webhook.Url == settings.WebhookUrl &&
            NashmiSandboxProfile.HasCaptureWebhook(webhook)) == true;
    }

    internal static void InvalidateSandboxToken(string clientId)
    {
        if (!string.IsNullOrEmpty(clientId))
            _accessTokens.TryRemove(clientId, out _);
    }

    private static string BasicAuthentication(PayPalCommerceSettings settings) =>
        $"Basic {Convert.ToBase64String(Encoding.UTF8.GetBytes($"{settings.ClientId}:{settings.SecretKey}"))}";

    /// <summary>
    /// Request remote service
    /// </summary>
    /// <typeparam name="TRequest">Request type</typeparam>
    /// <typeparam name="TResponse">Response type</typeparam>
    /// <param name="request">Request</param>
    /// <param name="settings">Plugin settings</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the response details
    /// </returns>
    public async Task<TResponse> RequestAsync<TRequest, TResponse>(TRequest request, PayPalCommerceSettings settings)
        where TRequest : IApiRequest where TResponse : IApiResponse
    {
        if (!NashmiSandboxProfile.IsConfigured(settings))
            throw new NopException("PayPal Sandbox checkout is unavailable.");

        using var requestMessage = CreateSandboxMessage(request);
        var authorization = request is GetAccessTokenRequest
            ? BasicAuthentication(settings)
            : $"Bearer {await GetAccessTokenAsync(settings)}";
        requestMessage.Headers.Add(HeaderNames.Authorization, authorization);

        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(
            settings.RequestTimeout ?? PayPalCommerceDefaults.RequestTimeout));
        return await SendAsync<TResponse>(_httpClient, requestMessage, timeout.Token);
    }

    internal static HttpRequestMessage CreateSandboxMessage(IApiRequest request)
    {
        if (request is not (GetAccessTokenRequest or Api.Orders.CreateOrderRequest or Api.Orders.GetOrderRequest or
            Api.Orders.CreateCaptureRequest or Api.Webhooks.GetWebhooksRequest or Api.Webhooks.CreateWebhookSignatureRequest))
            throw new NopException("This operation is unavailable for NASHMI PayPal Sandbox checkout.");
        if (request is Api.Orders.CreateOrderRequest create &&
            (create.Intent != "CAPTURE" || create.PaymentSource?.PayPal is null || create.PurchaseUnits is not { Count: 1 } ||
             create.PurchaseUnits[0]?.Amount?.CurrencyCode != "USD"))
            throw new NopException("Only a USD PayPal wallet capture order can be created in this Sandbox checkout.");

        //prepare request body, content is always JSON except for access token requests
        var requestString = JsonConvert.SerializeObject(request, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
        var requestContent = request is GetAccessTokenRequest accessTokenRequest
            ? new FormUrlEncodedContent(PayPalCommerceServiceManager.ObjectToDictionary(accessTokenRequest))
            : (ByteArrayContent)new StringContent(requestString, Encoding.Default, MimeTypes.ApplicationJson);

        //URL depends on environment
        var sandboxUri = new Uri(new Uri(PayPalCommerceDefaults.ServiceUrl.Sandbox), request.Path);
        if (sandboxUri.Scheme != Uri.UriSchemeHttps || sandboxUri.Host != "api-m.sandbox.paypal.com" ||
            !sandboxUri.IsDefaultPort || !string.IsNullOrEmpty(sandboxUri.UserInfo))
            throw new NopException("PayPal Sandbox request destination is invalid.");

        var requestMessage = new HttpRequestMessage(new HttpMethod(request.Method), sandboxUri)
        {
            Content = requestContent
        };

        requestMessage.Headers.Add(HeaderNames.UserAgent, PayPalCommerceDefaults.UserAgent);
        requestMessage.Headers.Add(HeaderNames.Accept, MimeTypes.ApplicationJson);
        requestMessage.Headers.Add(PayPalCommerceDefaults.PartnerHeader.Name, PayPalCommerceDefaults.PartnerHeader.Value);
        var requestId = request is Api.Orders.CreateCaptureRequest capture
            ? Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(Encoding.UTF8.GetBytes(capture.OrderId)))[..32]
            : Guid.NewGuid().ToString();
        requestMessage.Headers.Add("PayPal-Request-Id", requestId);
        requestMessage.Headers.Add("Prefer", "return=representation");
        return requestMessage;
    }

    internal static async Task<TResponse> SendAsync<TResponse>(HttpClient client, HttpRequestMessage request,
        CancellationToken cancellationToken) where TResponse : IApiResponse
    {
        using var timing = NashmiSandboxTiming.Measure(typeof(TResponse).Name);
        using var response = await client.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            if (typeof(TResponse) == typeof(Api.Orders.CreateCaptureResponse) &&
                response.StatusCode == System.Net.HttpStatusCode.UnprocessableEntity &&
                IsInstrumentDeclined(await response.Content.ReadAsStringAsync(cancellationToken)))
                throw new PayPalInstrumentDeclinedException();

            throw new NopException($"PayPal Sandbox request failed ({(int)response.StatusCode}).");
        }
        if (typeof(TResponse) == typeof(EmptyResponse))
            return default;

        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        return JsonConvert.DeserializeObject<TResponse>(body);
    }

    private static bool IsInstrumentDeclined(string response)
    {
        try
        {
            var error = JsonConvert.DeserializeAnonymousType(response, new { details = new[] { new { issue = "" } } });
            return error?.details is { Length: 1 } details && details[0]?.issue == "INSTRUMENT_DECLINED";
        }
        catch (JsonException)
        {
            return false;
        }
    }

    #endregion
}

internal sealed class PayPalInstrumentDeclinedException() : NopException("PayPal Sandbox declined the payment instrument.");
