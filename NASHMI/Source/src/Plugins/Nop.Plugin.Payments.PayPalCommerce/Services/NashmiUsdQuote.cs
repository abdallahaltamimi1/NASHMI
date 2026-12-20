using System.Globalization;
using Nop.Core;
using Nop.Plugin.Payments.PayPalCommerce.Services.Api.Models;
using Nop.Services.Orders;

namespace Nop.Plugin.Payments.PayPalCommerce.Services;

internal sealed record NashmiUsdQuote
{
    private const string RateKey = "Nashmi.PayPal.UsdPerJod";
    private const string TotalKey = "Nashmi.PayPal.JodTotal";
    private const string OrderKey = "Nashmi.PayPal.SandboxOrderId";
    private const string ApprovalKey = "Nashmi.PayPal.VerifiedApproval";
    private const string ReviewKey = "Nashmi.PayPal.Review";
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    internal NashmiUsdQuote(decimal jodTotal, decimal usdPerJod)
    {
        if (jodTotal <= 0 || usdPerJod is <= 0 or > 10)
            throw new NopException("The JOD total or USD exchange rate is invalid.");
        JodTotal = jodTotal;
        UsdPerJod = usdPerJod;
        if (UsdTotal <= 0)
            throw new NopException("The payable total is below one USD cent.");
    }

    internal decimal JodTotal { get; }
    internal decimal UsdPerJod { get; }
    internal decimal UsdTotal => decimal.Round(JodTotal * UsdPerJod, 2, MidpointRounding.AwayFromZero);

    internal OrderMoney ToPayPalAmount() => new()
    {
        CurrencyCode = "USD",
        Value = UsdTotal.ToString("0.00", Invariant)
    };

    internal void RequireAmount(Money amount)
    {
        if (!string.Equals(amount?.CurrencyCode, "USD", StringComparison.Ordinal) ||
            !decimal.TryParse(amount.Value, NumberStyles.AllowDecimalPoint, Invariant, out var value) ||
            value != UsdTotal)
            throw new NopException("The PayPal Sandbox amount or currency differs from the checkout quote.");
    }

    internal void RequireJodTotal(decimal? currentTotal)
    {
        if (currentTotal != JodTotal)
            throw new NopException("The JOD checkout total has changed. Start PayPal checkout again.");
    }

    internal PurchaseUnit RequireOrder(Order order, Guid reference, string merchantId)
    {
        if (order?.PurchaseUnits is not { Count: 1 })
            throw new NopException("The PayPal Sandbox order has invalid purchase details.");

        var unit = order.PurchaseUnits[0];
        if (!Guid.TryParse(unit.CustomId, out var customId) || customId != reference ||
            string.IsNullOrWhiteSpace(merchantId) || !string.Equals(unit.Payee?.MerchantId, merchantId, StringComparison.Ordinal))
            throw new NopException("The PayPal Sandbox order does not match the merchant or the local checkout.");
        RequireAmount(unit.Amount);
        return unit;
    }

    internal void RequireApprovedOrder(Order order, string orderId, Guid reference, string merchantId)
    {
        if (string.IsNullOrWhiteSpace(orderId) || order?.Id != orderId || order.Status != "APPROVED")
            throw new NopException("The PayPal Sandbox order has not been approved.");

        RequireOrder(order, reference, merchantId);
    }

    internal Capture RequireCompletedCapture(Order order, Guid reference, string merchantId)
    {
        RequireOrder(order, reference, merchantId);
        return RequireCaptureResult(order, order.Id);
    }

    internal Capture RequireCaptureResult(Order order, string orderId)
    {
        var capture = RequireCapture(order, orderId);
        if (order.Status != "COMPLETED" || capture.Status != "COMPLETED" || capture.FinalCapture == false)
            throw new NopException("PayPal Sandbox capture did not complete.");
        return capture;
    }

    internal Capture RequireCapture(Order order, string orderId)
    {
        if (string.IsNullOrWhiteSpace(orderId) || order?.Id != orderId ||
            order.PurchaseUnits is not { Count: 1 } ||
            order.PurchaseUnits[0]?.Payments?.Captures is not { Count: 1 } captures ||
            captures[0] is not { } capture || string.IsNullOrWhiteSpace(capture.Id))
            throw new NopException("The PayPal Sandbox capture could not be verified.");
        RequireAmount(capture.Amount);
        return capture;
    }

    internal void Save(CustomValues values, string orderId)
    {
        Put(values, RateKey, UsdPerJod.ToString(Invariant));
        Put(values, TotalKey, JodTotal.ToString(Invariant));
        Put(values, OrderKey, orderId);
        values.Remove(ApprovalKey);
    }

    internal static NashmiUsdQuote Read(CustomValues values, string orderId)
    {
        if (string.IsNullOrWhiteSpace(orderId) || !values.TryGetValue(OrderKey, out var binding) ||
            !string.Equals(binding.Value, orderId, StringComparison.Ordinal) ||
            !values.TryGetValue(TotalKey, out var total) ||
            !decimal.TryParse(total.Value, NumberStyles.AllowDecimalPoint, Invariant, out var jod) ||
            !values.TryGetValue(RateKey, out var rate) ||
            !decimal.TryParse(rate.Value, NumberStyles.AllowDecimalPoint, Invariant, out var usdPerJod))
            throw new NopException("The PayPal Sandbox quote is missing or does not match the order.");
        return new NashmiUsdQuote(jod, usdPerJod);
    }

    internal static string GetOrderId(CustomValues values) =>
        values.TryGetValue(OrderKey, out var entry) ? entry.Value : null;

    internal static void MarkApproved(CustomValues values) => Put(values, ApprovalKey, "true");

    internal static void SaveReview(CustomValues values, string review) => Put(values, ReviewKey, review);

    internal static bool MatchesReview(CustomValues values, string review) =>
        values.TryGetValue(ReviewKey, out var entry) && string.Equals(entry.Value, review, StringComparison.Ordinal);

    internal static bool HasVerifiedApproval(CustomValues values) =>
        values.TryGetValue(ApprovalKey, out var entry) && entry.Value == "true";

    private static void Put(CustomValues values, string key, string value)
    {
        values.Remove(key);
        values.Add(new CustomValue(key, value, displayToCustomer: false));
    }
}
