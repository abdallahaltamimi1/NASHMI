using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Nop.Core.Http;
using Nop.Plugin.Payments.PayPalCommerce.Domain;
using Nop.Plugin.Payments.PayPalCommerce.Factories;
using Nop.Plugin.Payments.PayPalCommerce.Models.Public;
using Nop.Plugin.Payments.PayPalCommerce.Services;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Web.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.Payments.PayPalCommerce.Controllers;

[AutoValidateAntiforgeryToken]
public class PayPalCommercePublicController : BasePublicController
{
    private const string CheckoutReviewKey = "Nashmi.PayPal.CheckoutReview";
    private const string ReviewView = "~/Plugins/Payments.PayPalCommerce/Views/Public/ConfirmOrder.cshtml";
    #region Fields

    private readonly ILocalizationService _localizationService;
    private readonly INotificationService _notificationService;
    private readonly IWebHelper _webHelper;
    private readonly PayPalCommerceModelFactory _modelFactory;

    #endregion

    #region Ctor

    public PayPalCommercePublicController(ILocalizationService localizationService,
        INotificationService notificationService,
        IWebHelper webHelper,
        PayPalCommerceModelFactory modelFactory)
    {
        _localizationService = localizationService;
        _notificationService = notificationService;
        _webHelper = webHelper;
        _modelFactory = modelFactory;
    }

    #endregion

    #region Methods

    #region Checkout

    public async Task<IActionResult> PluginPaymentInfo([FromServices] Services.PayPalCommerceServiceManager manager,
        [FromServices] PayPalCommerceSettings settings)
    {
        using var timing = NashmiSandboxTiming.Measure("payment-info-action");
        if (!(await manager.IsActiveAsync(settings)).Active)
            return RedirectToRoute(NopRouteNames.General.CART);

        var (enabled, loginRequired, cart) = await manager.CheckoutIsEnabledAsync();
        if (loginRequired)
            return RedirectToRoute(NopRouteNames.General.LOGIN, new { returnUrl = Url.RouteUrl(NopRouteNames.General.CART) });
        if (!enabled || cart?.Any() != true)
            return RedirectToRoute(NopRouteNames.General.CART);

        var reviewSignature = await manager.GetCheckoutReviewAsync(cart);
        if (HttpContext.Session.GetString(CheckoutReviewKey) != reviewSignature)
        {
            var review = await _modelFactory.PrepareOrderConfirmModelAsync(null, null, null, false);
            return ShowReview(review, reviewSignature);
        }

        var model = await _modelFactory.PrepareCheckoutPaymentInfoModelAsync();

        return View("~/Plugins/Payments.PayPalCommerce/Views/Public/PluginPaymentInfo.cshtml", model);
    }

    [ValidateCaptcha]
    [HttpPost]
    public async Task<IActionResult> ReviewOrder(bool captchaValid, string termsofservice, string reviewSignature,
        [FromServices] PayPalCommerceServiceManager manager, [FromServices] PayPalCommerceSettings settings)
    {
        var review = await _modelFactory.PrepareOrderConfirmModelAsync(null, null, null, false);
        if (review.LoginIsRequired)
            return RedirectToRoute(NopRouteNames.General.LOGIN, new { returnUrl = Url.RouteUrl(NopRouteNames.General.CART) });
        if (!review.CheckoutIsEnabled || !(await manager.IsActiveAsync(settings)).Active)
            return RedirectToRoute(NopRouteNames.General.CART);

        var (_, _, cart) = await manager.CheckoutIsEnabledAsync();
        if (cart?.Any() != true)
            return RedirectToRoute(NopRouteNames.General.CART);

        var currentReview = await manager.GetCheckoutReviewAsync(cart);
        await ValidateReviewAsync(review, captchaValid, termsofservice);
        if (review.Warnings.Any() || !string.IsNullOrEmpty(review.MinOrderTotalWarning) || reviewSignature != currentReview)
            return ShowReview(review, currentReview);

        HttpContext.Session.SetString(CheckoutReviewKey, currentReview);
        return RedirectToRoute(PayPalCommerceDefaults.Route.PaymentInfo);
    }

    private IActionResult ShowReview(OrderConfirmModel review, string reviewSignature)
    {
        review.BeforeApproval = true;
        review.ReviewSignature = reviewSignature;
        return View(ReviewView, review);
    }

    private async Task ValidateReviewAsync(OrderConfirmModel review, bool captchaValid, string terms)
    {
        if (review.DisplayCaptcha && !captchaValid)
            review.Warnings.Add(await _localizationService.GetResourceAsync("Common.WrongCaptchaMessage"));
        if (review.TermsOfServiceOnOrderConfirmPage && terms != "on")
            review.Warnings.Add(await _localizationService.GetResourceAsync("Checkout.TermsOfService.PleaseAccept"));
    }

    [CheckLanguageSeoCode(ignore: true)]
    public async Task<IActionResult> ValidateShoppingCart()
    {
        var warnings = await _modelFactory.GetShoppingCartWarningsAsync();
        if (warnings?.Any() ?? false)
            return ErrorJson(warnings.ToArray());

        return Json(new { success = true });
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder(int placement, string paymentSource, int cardId, bool saveCard)
    {
        using var timing = NashmiSandboxTiming.Measure("create-order-action");
        var review = HttpContext.Session.GetString(CheckoutReviewKey);
        if (string.IsNullOrEmpty(review))
            return Json(new { redirect = Url.RouteUrl(PayPalCommerceDefaults.Route.PaymentInfo) });

        var model = await _modelFactory.PrepareOrderModelAsync((ButtonPlacement)placement, null, paymentSource, cardId, saveCard, review);
        if (model.LoginIsRequired)
            return Json(new { redirect = Url.RouteUrl(NopRouteNames.General.LOGIN, new { returnUrl = Url.RouteUrl(NopRouteNames.General.CART) }) });

        if (!model.CheckoutIsEnabled)
            return Json(new { redirect = Url.RouteUrl(NopRouteNames.General.CART) });

        if (!string.IsNullOrEmpty(model.Error))
            return ErrorJson(model.Error);

        //customer can complete 3D Secure if prompted
        if (cardId > 0 && !string.IsNullOrEmpty(model.PayerActionUrl))
            return Json(new { redirect = model.PayerActionUrl });

        return Json(new { orderId = model.OrderId, status = model.Status });
    }

    [HttpPost]
    public async Task<IActionResult> GetOrderStatus(int placement, string orderId)
    {
        var model = await _modelFactory.PrepareOrderModelAsync((ButtonPlacement)placement, orderId, null, null, false);
        if (!string.IsNullOrEmpty(model.Error))
            return ErrorJson(model.Error);

        return Json(new { status = model.Status, payerAction = model.PayerActionUrl });
    }

    [HttpPost]
    public async Task<IActionResult> UpdateOrderShipping(OrderShippingModel model)
    {
        model = await _modelFactory.PrepareOrderShippingModelAsync(model);
        if (!string.IsNullOrEmpty(model.Error))
            return ErrorJson(model.Error);

        return Json(new { success = true });
    }

    [HttpPost]
    public async Task<IActionResult> ApproveOrder(string orderId, string liabilityShift)
    {
        using var timing = NashmiSandboxTiming.Measure("approve-order-action");
        var model = await _modelFactory.PrepareOrderCompletedModelAsync(orderId, liabilityShift, requireReview: true);
        if (model.LoginIsRequired)
            return Json(new { redirect = Url.RouteUrl(NopRouteNames.General.LOGIN, new { returnUrl = Url.RouteUrl(NopRouteNames.General.CART) }) });

        if (model.CaptureState == SandboxCaptureState.Paid)
            return Json(new { redirect = Url.RouteUrl(NopRouteNames.Standard.CHECKOUT_COMPLETED, new { orderId = model.OrderId }) });

        if (!string.IsNullOrEmpty(model.OrderId))
        {
            return Json(new
            {
                status = model.CaptureState.ToString().ToLowerInvariant(),
                orderDetails = Url.RouteUrl(NopRouteNames.Standard.ORDER_DETAILS, new { orderId = model.OrderId })
            });
        }

        HttpContext.Session.Remove(CheckoutReviewKey);
        return Json(new { status = model.CheckoutIsEnabled ? "review" : "unconfirmed" });
    }

    public async Task<IActionResult> ConfirmOrder(string orderId, string token, string liabilityShift, bool approve)
    {
        using var timing = NashmiSandboxTiming.Measure("confirm-get");
        if (string.IsNullOrEmpty(liabilityShift))
            liabilityShift = _webHelper.QueryString<string>("liability_shift");

        var model = await _modelFactory.PrepareOrderConfirmModelAsync(orderId, token, liabilityShift, approve);
        if (model.LoginIsRequired)
            return RedirectToRoute(NopRouteNames.General.LOGIN, new { returnUrl = Url.RouteUrl(NopRouteNames.General.CART) });

        if (!model.CheckoutIsEnabled)
            return RedirectToRoute(NopRouteNames.General.CART);

        if (!string.IsNullOrEmpty(model.Error))
            _notificationService.ErrorNotification(model.Error);

        return View("~/Plugins/Payments.PayPalCommerce/Views/Public/ConfirmOrder.cshtml", model);
    }

    [ValidateCaptcha]
    [HttpPost]
    public async Task<IActionResult> ConfirmOrderPost(string orderId, string orderGuid, string liabilityShift, bool captchaValid, string termsofservice)
    {
        using var timing = NashmiSandboxTiming.Measure("confirm-post");
        var model = await _modelFactory.PrepareOrderConfirmModelAsync(orderId, orderGuid, null, false);
        if (model.LoginIsRequired)
            return RedirectToRoute(NopRouteNames.General.LOGIN, new { returnUrl = Url.RouteUrl(NopRouteNames.General.CART) });

        if (!model.CheckoutIsEnabled)
            return RedirectToRoute(NopRouteNames.General.CART);

        if (!string.IsNullOrEmpty(model.Error))
            _notificationService.ErrorNotification(model.Error);

        await ValidateReviewAsync(model, captchaValid, termsofservice);
        if (model.Warnings.Any() || !string.IsNullOrEmpty(model.MinOrderTotalWarning))
            return View("~/Plugins/Payments.PayPalCommerce/Views/Public/ConfirmOrder.cshtml", model);

        var completedModel = await _modelFactory.PrepareOrderCompletedModelAsync(orderId, liabilityShift);

        if (!string.IsNullOrEmpty(completedModel.Error))
        {
            _notificationService.ErrorNotification(completedModel.Error);
            return View("~/Plugins/Payments.PayPalCommerce/Views/Public/ConfirmOrder.cshtml", model);
        }

        return RedirectToOrderResult(completedModel);
    }

    private IActionResult RedirectToOrderResult(OrderCompletedModel order) => !string.IsNullOrEmpty(order.OrderId)
        ? RedirectToRoute(order.CaptureState == SandboxCaptureState.Paid
            ? NopRouteNames.Standard.CHECKOUT_COMPLETED : NopRouteNames.Standard.ORDER_DETAILS, new { orderId = order.OrderId })
        : RedirectToRoute(NopRouteNames.General.CART);

    [HttpPost]
    public async Task<IActionResult> AppleTransactionInfo(int placement)
    {
        var model = await _modelFactory.PrepareApplePayModelAsync((ButtonPlacement)placement);
        if (model.LoginIsRequired)
            return Json(new { redirect = Url.RouteUrl(NopRouteNames.General.LOGIN, new { returnUrl = Url.RouteUrl(NopRouteNames.General.CART) }) });

        if (!model.CheckoutIsEnabled)
            return Json(new { redirect = Url.RouteUrl(NopRouteNames.General.CART) });

        if (!string.IsNullOrEmpty(model.Error))
            return ErrorJson(model.Error);

        var totalItem = model.Items.FirstOrDefault(item => item.Type == "TOTAL");
        var items = model.Items.Where(item => item.Type != "TOTAL");

        var transactionInfo = new
        {
            currencyCode = model.CurrencyCode,
            billingContact = model.BillingAddress is null ? null : new
            {
                emailAddress = model.BillingAddress.Email,
                givenName = model.BillingAddress.FirstName,
                familyName = model.BillingAddress.LastName,
                addressLines = model.BillingAddress.AddressLines?.Where(line => !string.IsNullOrEmpty(line)).ToArray(),
                locality = model.BillingAddress.City,
                subAdministrativeArea = model.BillingAddress.County,
                administrativeArea = model.BillingAddress.State,
                countryCode = model.BillingAddress.Country,
                postalCode = model.BillingAddress.PostalCode
            },
            shippingContact = model.ShippingAddress is null ? null : new
            {
                emailAddress = model.ShippingAddress.Email,
                givenName = model.ShippingAddress.FirstName,
                familyName = model.ShippingAddress.LastName,
                addressLines = model.ShippingAddress.AddressLines?.Where(line => !string.IsNullOrEmpty(line)).ToArray(),
                locality = model.ShippingAddress.City,
                administrativeArea = model.ShippingAddress.State,
                countryCode = model.ShippingAddress.Country,
                postalCode = model.ShippingAddress.PostalCode
            },
            //shippingType = model.ShippingAddress is null ? null : (model.ShippingAddress.PickupInStore ? "storePickup" : "shipping"),
            //shippingContactEditingMode = model.ShippingAddress is null ? null : "storePickup",
            shippingMethods = model.ShippingOptions
                ?.Select(option => new { identifier = option.Id, amount = option.Price, label = option.Label, detail = option.Description })
                .ToArray(),
            total = new { label = totalItem.Label, type = totalItem.Status, amount = totalItem.Price },
            lineItems = items
                .Select(item => new { label = item.Label, type = item.Status, amount = item.Price })
                .ToArray()
        };

        return Json(new { transactionInfo = transactionInfo });
    }

    [HttpPost]
    public async Task<IActionResult> UpdateAppleShipping(ApplePayShippingModel model)
    {
        model = await _modelFactory.PrepareApplePayShippingModelAsync(model);
        if (!string.IsNullOrEmpty(model.Error))
            return ErrorJson(model.Error);

        var totalItem = model.Items.FirstOrDefault(item => item.Type == "TOTAL");
        var items = model.Items.Where(item => item.Type != "TOTAL");

        //update total, items and shipping methods
        var shippingMethods = model.ShippingOptions
            ?.Select(option => new { identifier = option.Id, amount = option.Price, label = option.Label, detail = option.Description })
            .ToArray();
        var total = new { label = totalItem.Label, type = totalItem.Status, amount = totalItem.Price };
        var lineItems = items
            .Select(item => new { label = item.Label, type = item.Status, amount = item.Price })
            .ToArray();

        return Json(new { shippingMethods = shippingMethods, total = total, lineItems = lineItems });
    }

    [HttpPost]
    public async Task<IActionResult> GoogleTransactionInfo(int placement)
    {
        var model = await _modelFactory.PrepareGooglePayModelAsync((ButtonPlacement)placement);
        if (model.LoginIsRequired)
            return Json(new { redirect = Url.RouteUrl(NopRouteNames.General.LOGIN, new { returnUrl = Url.RouteUrl(NopRouteNames.General.CART) }) });

        if (!model.CheckoutIsEnabled)
            return Json(new { redirect = Url.RouteUrl(NopRouteNames.General.CART) });

        if (!string.IsNullOrEmpty(model.Error))
            return ErrorJson(model.Error);

        var totalItem = model.Items.FirstOrDefault(item => item.Type == "TOTAL");
        var items = model.Items.Where(item => item.Type != "TOTAL");

        var transactionInfo = new
        {
            currencyCode = model.CurrencyCode,
            countryCode = model.Country,
            checkoutOption = "DEFAULT",
            totalPriceStatus = totalItem.Status,
            totalPrice = totalItem.Price,
            totalPriceLabel = totalItem.Label,
            displayItems = items.Select(item => new
            {
                type = item.Type,
                label = item.Label,
                price = item.Price,
                status = item.Status
            }).ToArray()
        };

        var callbacks = new List<string> { "PAYMENT_AUTHORIZATION" };
        if (model.ShippingIsRequired)
            callbacks.AddRange(new List<string> { "SHIPPING_ADDRESS", "SHIPPING_OPTION" });

        return Json(new { transactionInfo = transactionInfo, shipping = model.ShippingIsRequired, callbacks = callbacks.ToArray() });
    }

    [HttpPost]
    public async Task<IActionResult> CheckGoogleShipping(int placement, int? productId)
    {
        var (shippingIsRequired, error) = await _modelFactory.CheckShippingIsRequiredAsync(productId);
        if (!string.IsNullOrEmpty(error))
            return ErrorJson(error);

        return Json(new { shippingIsRequired = shippingIsRequired && placement != (int)ButtonPlacement.PaymentMethod });
    }

    [HttpPost]
    public async Task<IActionResult> UpdateGoogleShipping(GooglePayShippingModel model)
    {
        model = await _modelFactory.PrepareGooglePayShippingModelAsync(model);
        if (!string.IsNullOrEmpty(model.Error))
            return ErrorJson(model.Error);

        var totalItem = model.Items.FirstOrDefault(item => item.Type == "TOTAL");
        var items = model.Items.Where(item => item.Type != "TOTAL");

        var transactionInfo = new
        {
            currencyCode = model.CurrencyCode,
            countryCode = model.Country,
            checkoutOption = "DEFAULT",
            totalPriceStatus = totalItem.Status,
            totalPrice = totalItem.Price,
            totalPriceLabel = totalItem.Label,
            displayItems = items.Select(item => new
            {
                type = item.Type,
                label = item.Label,
                price = item.Price,
                status = item.Status
            }).ToArray()
        };

        var options = model.Options?.Select(option => new
        {
            id = option.Id,
            label = option.Label,
            description = option.Description
        }).ToArray();

        return Json(new { transactionInfo = transactionInfo, options = new { shippingOptions = options, defaultSelectedOptionId = model.OptionId } });
    }

    #endregion

    [HttpPost]
    public async Task<IActionResult> CreateSetupToken()
    {
        var model = await _modelFactory.PrepareSetupTokenModelAsync();
        if (model.LoginIsRequired)
            return Json(new { redirect = Url.RouteUrl(NopRouteNames.General.LOGIN, new { returnUrl = Url.RouteUrl(NopRouteNames.General.CART) }) });

        if (!model.CheckoutIsEnabled)
            return Json(new { redirect = Url.RouteUrl(NopRouteNames.General.CART) });

        if (!string.IsNullOrEmpty(model.Error))
            return ErrorJson(model.Error);

        return Json(new { status = model.Status, redirect = model.PayerActionUrl });
    }

    public async Task<IActionResult> ApproveToken(string approvalTokenId)
    {
        if (string.IsNullOrEmpty(approvalTokenId))
            approvalTokenId = _webHelper.QueryString<string>("approval_token_id");

        //create new recurring order
        var orderModel = await _modelFactory.PrepareRecurringOrderModelAsync(approvalTokenId);
        if (orderModel.LoginIsRequired)
            return RedirectToRoute(NopRouteNames.General.LOGIN, new { returnUrl = Url.RouteUrl(NopRouteNames.General.CART) });

        if (!orderModel.CheckoutIsEnabled)
            return RedirectToRoute(NopRouteNames.General.CART);

        if (!string.IsNullOrEmpty(orderModel.Error))
        {
            _notificationService.ErrorNotification(orderModel.Error);
            return RedirectToRoute(NopRouteNames.General.CART);
        }

        //order is created, let's approve it
        var liabilityShift = string.Empty;
        var approvedModel = await _modelFactory.PrepareOrderApprovedModelAsync(orderModel.OrderId, liabilityShift);

        if (!string.IsNullOrEmpty(approvedModel.Error))
        {
            _notificationService.ErrorNotification(approvedModel.Error);
            return RedirectToRoute(NopRouteNames.General.CART);
        }

        //order is approved but the customer must confirm it before (if not yet completed)
        if (!approvedModel.PayNow)
            return RedirectToRoute(PayPalCommerceDefaults.Route.ConfirmOrder, new { orderId = approvedModel.OrderId, liabilityShift = liabilityShift });

        //or pay it right now
        var completedModel = await _modelFactory.PrepareOrderCompletedModelAsync(orderModel.OrderId, liabilityShift);
        if (!string.IsNullOrEmpty(completedModel.Error))
        {
            _notificationService.ErrorNotification(completedModel.Error);
            return RedirectToRoute(NopRouteNames.General.CART);
        }

        return RedirectToOrderResult(completedModel);
    }

    #region Payment tokens

    public async Task<IActionResult> PaymentTokens()
    {
        var model = await _modelFactory.PreparePaymentTokenListModelAsync();
        if (!model.VaultIsEnabled)
            return RedirectToRoute(NopRouteNames.General.CUSTOMER_INFO);

        if (!string.IsNullOrEmpty(model.Error))
            _notificationService.ErrorNotification(model.Error);

        return View("~/Plugins/Payments.PayPalCommerce/Views/Public/PaymentTokens.cshtml", model);

    }

    [HttpPost]
    public async Task<IActionResult> PaymentTokensDelete(int tokenId)
    {
        var model = await _modelFactory.PreparePaymentTokenListModelAsync(deleteTokenId: tokenId);
        if (!model.VaultIsEnabled)
            return Json(new { redirect = Url.RouteUrl(NopRouteNames.General.CUSTOMER_INFO) });

        if (!string.IsNullOrEmpty(model.Error))
            return ErrorJson(model.Error);

        return Json(new { redirect = Url.RouteUrl(PayPalCommerceDefaults.Route.PaymentTokens) });
    }

    [HttpPost]
    public async Task<IActionResult> PaymentTokensMarkDefault(int tokenId)
    {
        var model = await _modelFactory.PreparePaymentTokenListModelAsync(defaultTokenId: tokenId);
        if (!model.VaultIsEnabled)
            return Json(new { redirect = Url.RouteUrl(NopRouteNames.General.CUSTOMER_INFO) });

        if (!string.IsNullOrEmpty(model.Error))
            return ErrorJson(model.Error);

        return Json(new { redirect = Url.RouteUrl(PayPalCommerceDefaults.Route.PaymentTokens) });
    }

    [HttpPost]
    public async Task<IActionResult> GetSavedCards(int placement)
    {
        var model = await _modelFactory.PrepareSavedCardListModelAsync((ButtonPlacement)placement);
        if (!string.IsNullOrEmpty(model.Error))
            return ErrorJson(model.Error);

        if (model.PaymentTokens?.Any() != true)
            return Json(new { });

        var cards = model.PaymentTokens.Select(token => new { id = token.Id, label = token.Title }).ToArray();

        return Json(new { cards = cards, defaultId = model.PaymentTokens.FirstOrDefault().Id });
    }

    #endregion

    #endregion
}
