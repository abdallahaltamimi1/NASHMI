using Nop.Core.Domain.Discounts;
using Nop.Core.Domain.Orders;
using Nop.Services.Catalog;
using Nop.Services.Configuration;
using Nop.Services.Customers;
using Nop.Services.Discounts;
using Nop.Services.Localization;
using Nop.Services.Orders;
using Nop.Services.Plugins;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Plugin.DiscountRules.Nashmi;

public sealed class CampaignRequirement(
    IDiscountService discounts,
    ICustomerService customers,
    IOrderService orders,
    IShoppingCartService carts,
    ICategoryService categories,
    IProductService products,
    ILocalizationService localization,
    ISettingService settings,
    INopUrlHelper routes) : BasePlugin, IDiscountRequirementRule
{
    public const string SystemName = "DiscountRequirement.NashmiCampaign";
    public const string PublicMarker = "NASHMI Phase 4 | ";
    public const string WelcomeMarker = PublicMarker + "welcome";
    public const string FirstOrderDiscountSetting = "nashmi.discounts.firstorder.id";

    public string GetConfigurationUrl(int discountId, int? discountRequirementId) =>
        routes.RouteUrl("NashmiDiscountRequirement", new { discountId, discountRequirementId });

    public async Task<DiscountRequirementValidationResult> CheckRequirementAsync(DiscountRequirementValidationRequest request)
    {
        var requirement = await discounts.GetDiscountRequirementByIdAsync(request.DiscountRequirementId);
        var discount = requirement == null ? null : await discounts.GetDiscountByIdAsync(requirement.DiscountId);
        if (discount == null || request.Customer == null || request.Store == null || !discount.RequiresCouponCode)
            return new DiscountRequirementValidationResult();

        var codes = await customers.ParseAppliedDiscountCouponCodesAsync(request.Customer);
        string first = null;
        if (codes.Length > 0)
        {
            var activeDiscounts = await discounts.GetAllDiscountsAsync();
            var activeCodes = codes.Where(code => activeDiscounts.Any(candidate => candidate.RequiresCouponCode &&
                string.Equals(candidate.CouponCode, code, StringComparison.OrdinalIgnoreCase))).ToArray();
            first = activeCodes.FirstOrDefault();
            if (activeCodes.Length > 1)
            {
                // Existing third-party coupons take precedence. Among campaigns, use the first saved code.
                var campaignRules = await discounts.GetAllDiscountRequirementsAsync();
                var campaignIds = campaignRules.Where(rule => rule.DiscountRequirementRuleSystemName == SystemName)
                    .Select(rule => rule.DiscountId).ToHashSet();
                if (activeDiscounts.Any(candidate => !campaignIds.Contains(candidate.Id) && candidate.RequiresCouponCode &&
                    activeCodes.Contains(candidate.CouponCode, StringComparer.OrdinalIgnoreCase)))
                    return await RejectAsync("Nashmi.Discounts.OneCode");
            }
        }
        if (first != null && !string.Equals(first, discount.CouponCode, StringComparison.OrdinalIgnoreCase))
            return await RejectAsync("Nashmi.Discounts.OneCode");

        if (discount.Id == await settings.GetSettingByKeyAsync<int>(FirstOrderDiscountSetting))
        {
            if (!await customers.IsRegisteredAsync(request.Customer))
                return await RejectAsync("Nashmi.Discounts.SignIn");

            // A pending, processing or complete order makes the account ineligible.
            var previous = await orders.SearchOrdersAsync(storeId: request.Store.Id, customerId: request.Customer.Id,
                osIds: [(int)OrderStatus.Pending, (int)OrderStatus.Processing, (int)OrderStatus.Complete], pageSize: 1);
            if (previous.TotalCount > 0)
                return await RejectAsync("Nashmi.Discounts.FirstOrderOnly");
        }

        // Check cart scope when a new code is entered. Keep a saved code removable
        // when quantities change or the shopper later removes the eligible line.
        if (first == null && (discount.DiscountType is DiscountType.AssignedToSkus or DiscountType.AssignedToCategories))
        {
            var cart = await carts.GetShoppingCartAsync(request.Customer, ShoppingCartType.ShoppingCart, request.Store.Id);
            var eligible = await cart.AnyAwaitAsync(item => new ValueTask<bool>(MatchesAsync(discount, item.ProductId)));
            if (!eligible)
                return await RejectAsync("Nashmi.Discounts.EligibleItem");
        }

        return new DiscountRequirementValidationResult { IsValid = true };
    }

    private async Task<bool> MatchesAsync(Discount discount, int productId)
    {
        if (discount.DiscountType == DiscountType.AssignedToSkus)
            return await products.GetDiscountAppliedToProductAsync(productId, discount.Id) != null;

        var mappings = await categories.GetProductCategoriesByProductIdAsync(productId);
        var assigned = await categories.GetCategoriesByAppliedDiscountAsync(discount.Id);
        var assignedIds = assigned.Select(category => category.Id).ToHashSet();
        foreach (var mapping in mappings)
        {
            var categoryId = mapping.CategoryId;
            while (categoryId > 0)
            {
                if (assignedIds.Contains(categoryId))
                    return true;
                if (!discount.AppliedToSubCategories)
                    break;
                categoryId = (await categories.GetCategoryByIdAsync(categoryId))?.ParentCategoryId ?? 0;
            }
        }

        return false;
    }

    private async Task<DiscountRequirementValidationResult> RejectAsync(string resource) =>
        new() { UserError = await localization.GetResourceAsync(resource) };
}
