using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Orders;
using Nop.Core.Http;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Media;
using Nop.Services.Plugins;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.Widgets.NashmiAI.Controllers;

[CheckAccessPublicStore]
[CheckAccessClosedStore]
[AutoValidateAntiforgeryToken]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed partial class AssistantController(ISettingService settings, IPluginService plugins, IWorkContext work,
    IStoreContext stores, ILanguageService languages, QueryRateLimit rateLimit, CatalogReader catalog,
    VoucherReader vouchers, IProductRanker ranker, IPictureService pictures) : Controller
{
    [GeneratedRegex(@"\A[A-Za-z0-9_-]{1,32}\z")]
    private static partial Regex CouponFormat();

    [GeneratedRegex(@"\A[\p{L}\p{Nd}][\p{L}\p{Nd} .-]{0,23}\z")]
    private static partial Regex SizeFormat();

    [HttpPost("nashmi-ai/query")]
    [Consumes("application/json")]
    [RequestSizeLimit(4096)]
    public async Task<IActionResult> Query([FromBody] AssistantQuery request, CancellationToken cancellationToken)
    {
        if (await plugins.GetPluginDescriptorBySystemNameAsync<NashmiAiPlugin>(NashmiAiPlugin.SystemName) == null)
            return NotFound();

        var options = await settings.LoadSettingAsync<NashmiAiSettings>();
        if (!options.Enabled)
            return NotFound();

        var workingLanguage = await work.GetWorkingLanguageAsync();
        var language = request?.Language ?? (workingLanguage.LanguageCulture.StartsWith("ar", StringComparison.OrdinalIgnoreCase) ? "ar" : "en");
        var arabic = language == "ar";
        if (!rateLimit.TryAcquire(HttpContext.Connection.RemoteIpAddress, out var retryAfter))
        {
            Response.Headers.RetryAfter = retryAfter.ToString(System.Globalization.CultureInfo.InvariantCulture);
            return StatusCode(StatusCodes.Status429TooManyRequests, new
            {
                message = arabic ? "أعد المحاولة بعد قليل." : "Please wait before trying again."
            });
        }

        if (!ModelState.IsValid || request == null || language is not ("ar" or "en"))
            return Invalid(arabic);

        request = request with
        {
            Query = Clean(request.Query),
            Size = Clean(request.Size),
            CouponCode = Clean(request.CouponCode)?.ToUpperInvariant()
        };
        var ids = request.ProductIds ?? [];
        var intent = request.Storefront && request.Query != null && ids.Length == 0 ? ShoppingIntent.Read(request.Query) : null;
        if (intent != null)
        {
            var coupon = request.CouponCode ?? intent.Coupon;
            var couponOnly = coupon != null && !intent.HasFilters && intent.Size == null && intent.Budget == null;
            request = request with
            {
                Query = couponOnly ? null : request.Query,
                Size = request.Size ?? intent.Size,
                MaxBudgetJod = request.MaxBudgetJod ?? intent.Budget,
                CouponCode = coupon
            };
        }
        var catalogRequested = request.Query != null || request.CategoryId.HasValue || ids.Length > 0 ||
            request.Size != null || request.MaxBudgetJod.HasValue;
        if ((!catalogRequested && request.CouponCode == null) || ids.Any(id => id <= 0) ||
            ids.Distinct().Count() != ids.Length ||
            (request.Size != null && !SizeFormat().IsMatch(request.Size)) ||
            (request.CouponCode != null && !CouponFormat().IsMatch(request.CouponCode)) ||
            (request.Query?.Any(char.IsControl) ?? false))
            return Invalid(arabic);

        var store = await stores.GetCurrentStoreAsync();
        var languageId = (await languages.GetAllLanguagesAsync(storeId: store.Id))
            .FirstOrDefault(item => item.LanguageCulture.Split('-')[0].Equals(language, StringComparison.OrdinalIgnoreCase))?.Id;
        if (languageId == null)
            return Invalid(arabic);

        var entries = catalogRequested
            ? await catalog.ReadAsync(request, await work.GetCurrentCustomerAsync(), store, languageId.Value, intent, cancellationToken)
            : [];
        var precise = intent?.HasFilters == true || request.Size != null || request.MaxBudgetJod.HasValue;
        var ranked = request.UseAi && request.Query != null && ids.Length == 0 && entries.Count > 1
            && (!request.Storefront || !precise)
            ? await RankAsync(options.Model, request, entries.Select(entry => entry.Candidate).ToArray(), cancellationToken)
            : new RankResult("not_requested", []);

        var orderedIds = ranked.Ids.Concat(entries.Select(entry => entry.Fact.Id)).Distinct();
        var facts = entries.ToDictionary(entry => entry.Fact.Id, entry => entry.Fact);
        var results = orderedIds.Where(facts.ContainsKey).Take(ids.Length == 0 ? 4 : ids.Length).Select(id => facts[id]).ToArray();
        if (request.Storefront)
        {
            for (var i = 0; i < results.Length; i++)
            {
                var product = results[i];
                var picture = (await pictures.GetPicturesByProductIdAsync(product.Id, 1)).FirstOrDefault();
                var (imageUrl, _) = await pictures.GetPictureUrlAsync(picture, 240);
                var cartUrl = Url.RouteUrl(NopRouteNames.Ajax.ADD_PRODUCT_TO_CART_DETAILS,
                    new { productId = product.Id, shoppingCartTypeId = (int)ShoppingCartType.ShoppingCart });
                results[i] = product with { ImageUrl = imageUrl, CartUrl = cartUrl };
            }
        }
        var voucher = request.CouponCode == null ? null
            : await vouchers.CheckAsync(request.CouponCode, await work.GetCurrentCustomerAsync(), store, arabic);

        return Json(new
        {
            language,
            direction = arabic ? "rtl" : "ltr",
            currency = "JOD",
            providerStatus = ranked.Status,
            providerElapsedMs = ranked.ElapsedMs,
            providerLoadMs = ranked.LoadMs,
            products = request.Storefront ? (object)results.Select(product => new
            {
                id = product.Id,
                name = product.Name,
                url = product.Url,
                imageUrl = product.ImageUrl,
                cartUrl = product.CartUrl,
                variants = product.Variants.Select(variant => new
                {
                    size = variant.Size,
                    sizeLabel = variant.SizeLabel,
                    availability = variant.Availability,
                    priceJod = variant.PriceJod,
                    unitDiscountJod = variant.UnitDiscountJod,
                    attributeMappingId = variant.AttributeMappingId,
                    attributeValueId = variant.AttributeValueId
                }).ToArray()
            }).ToArray() : results,
            voucher = request.Storefront && voucher != null ? (object)new
            {
                code = voucher.Code,
                status = voucher.Status,
                message = voucher.Message
            } : voucher,
            message = Message(arabic, catalogRequested, results.Length)
        });
    }

    private async Task<RankResult> RankAsync(string model, AssistantQuery query, RankingCandidate[] candidates,
        CancellationToken cancellationToken)
    {
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        if (query.Storefront)
            deadline.CancelAfter(TimeSpan.FromSeconds(4));
        try
        {
            return await ranker.RankAsync(model, query.Query, candidates, deadline.Token);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested && deadline.IsCancellationRequested)
        {
            return new RankResult("timeout", []);
        }
    }

    private IActionResult Invalid(bool arabic) => BadRequest(new
    {
        message = arabic ? "تحقق من المدخلات وأعد المحاولة." : "Check the request fields and try again."
    });

    private static string Clean(string value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string Message(bool arabic, bool catalogRequested, int count) => (arabic, catalogRequested, count) switch
    {
        (true, true, 0) => "لا توجد منتجات مطابقة لهذه الخيارات.",
        (false, true, 0) => "No products matched these options.",
        (true, true, _) => "الأسعار بالدينار الأردني للوحدة حسب إعدادات السلة الحالية.",
        (false, true, _) => "Unit prices are in JOD for the current store context.",
        _ => null
    };
}
