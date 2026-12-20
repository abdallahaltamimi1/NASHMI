using System.Globalization;
using Nop.Plugin.Payments.PayPalCommerce.Domain;
using Nop.Plugin.Payments.PayPalCommerce.Services.Api.Models;

namespace Nop.Plugin.Payments.PayPalCommerce.Services;

internal static class NashmiSandboxProfile
{
    public static PayPalCommerceSettings Load(bool development, Func<string, string> read,
        NashmiSandboxCredentials saved = null)
    {
        string Get(string name) => read("NASHMI_PAYPAL_SANDBOX_" + name)?.Trim();

        var enabled = development && (saved?.EnableCheckout ??
            (bool.TryParse(Get("ENABLE_CHECKOUT"), out var optIn) && optIn));
        var rate = decimal.TryParse(saved == null ? Get("USD_PER_JOD") : saved.UsdPerJod, NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out var configuredRate) ? configuredRate : 0m;

        return new PayPalCommerceSettings
        {
            NashmiSandboxOptIn = enabled,
            NashmiUsdPerJod = rate,
            UseSandbox = true,
            SetCredentialsManually = true,
            ClientId = saved == null ? Get("CLIENT_ID") : saved.ClientId,
            SecretKey = saved == null ? Get("CLIENT_SECRET") : saved.ClientSecret,
            MerchantId = saved == null ? Get("MERCHANT_ID") : saved.MerchantId,
            WebhookUrl = saved == null ? Get("WEBHOOK_URL") : saved.WebhookUrl,
            PaymentType = PaymentType.Capture,
            DisplayButtonsOnPaymentMethod = true,
            ImmediatePaymentRequired = true,
            OrderValidityInterval = 5 * 60,
            DisabledFunding = "card,credit,paylater,venmo",
            StyleLayout = "vertical",
            StyleColor = "gold",
            StyleShape = "rect",
            StyleLabel = "paypal",
            StyleTagline = "false"
        };
    }

    public static bool IsConfigured(PayPalCommerceSettings settings) =>
        settings is { UseSandbox: true, NashmiSandboxOptIn: true, NashmiUsdPerJod: > 0 and <= 10,
            PaymentType: PaymentType.Capture } &&
        !string.IsNullOrWhiteSpace(settings.ClientId) &&
        !string.IsNullOrWhiteSpace(settings.SecretKey) &&
        !string.IsNullOrWhiteSpace(settings.MerchantId) &&
        IsWebhookUrl(settings.WebhookUrl);

    internal static bool IsWebhookUrl(string value) =>
        Uri.TryCreate(value, UriKind.Absolute, out var webhook) &&
        webhook.Scheme == Uri.UriSchemeHttps && !webhook.IsLoopback && string.IsNullOrEmpty(webhook.UserInfo) &&
        string.IsNullOrEmpty(webhook.Query) && string.IsNullOrEmpty(webhook.Fragment) &&
        webhook.AbsolutePath.EndsWith("/Plugins/PayPalCommerce/Webhook", StringComparison.OrdinalIgnoreCase);

    internal static bool HasCaptureWebhook(Webhook webhook) =>
        !string.IsNullOrWhiteSpace(webhook?.Id) &&
        webhook.EventTypes?.Any(eventType => eventType.Name is "PAYMENT.CAPTURE.COMPLETED" or "*") == true;
}
