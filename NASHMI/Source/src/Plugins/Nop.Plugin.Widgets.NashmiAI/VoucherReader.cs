using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Directory;
using Nop.Core.Domain.Discounts;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Stores;
using Nop.Services.Catalog;
using Nop.Services.Directory;
using Nop.Services.Discounts;
using Nop.Services.Orders;

namespace Nop.Plugin.Widgets.NashmiAI;

public sealed class VoucherReader(IDiscountService discounts, IShoppingCartService carts, IProductService products,
    ICategoryService categories, ICurrencyService currencies, CurrencySettings currencySettings)
{
    public async Task<VoucherFact> CheckAsync(string code, Customer customer, Store store, bool arabic)
    {
        var campaigns = await discounts.GetAllDiscountsAsync(couponCode: code);
        var publicMatches = campaigns.Where(item => item.RequiresCouponCode &&
            string.Equals(item.CouponCode, code, StringComparison.OrdinalIgnoreCase) &&
            item.AdminComment?.StartsWith("NASHMI Phase 4 | ", StringComparison.Ordinal) == true).ToArray();
        if (publicMatches.Length != 1)
            return new(code, "invalid", arabic ? "رمز الخصم غير متاح." : "This coupon is unavailable.");

        var campaign = publicMatches[0];
        var cart = await carts.GetShoppingCartAsync(customer, ShoppingCartType.ShoppingCart, store.Id);
        var validation = await discounts.ValidateDiscountAsync(campaign, customer, [code]);
        decimal? amount = null;
        if (!campaign.UsePercentage)
        {
            var primary = await currencies.GetCurrencyByIdAsync(currencySettings.PrimaryStoreCurrencyId);
            var jod = await currencies.GetCurrencyByCodeAsync("JOD");
            if (primary != null && jod != null)
                amount = await currencies.ConvertCurrencyAsync(campaign.DiscountAmount, primary, jod);
        }

        var percentage = campaign.UsePercentage ? campaign.DiscountPercentage : (decimal?)null;
        if (cart.Count == 0)
            return new(code, "needs_cart", arabic ? "أضف منتجات للسلة للتحقق من الأهلية." :
                "Add products to the cart to check eligibility.", percentage, amount);

        if (!validation.IsValid || !await CartMatchesAsync(campaign, cart))
            return new(code, "ineligible", arabic ? "السلة أو الحساب لا يستوفي شروط هذا الرمز." :
                "The cart or account does not meet this coupon's conditions.", percentage, amount);

        return new(code, "eligible", arabic ? "الرمز مؤهل للسلة الحالية، ويُحسب الخصم عند تطبيقه." :
            "This coupon is eligible for the current cart. The discount is calculated when applied.", percentage, amount);
    }

    private async Task<bool> CartMatchesAsync(Discount campaign, IList<ShoppingCartItem> cart)
    {
        if (campaign.DiscountType is DiscountType.AssignedToOrderSubTotal or DiscountType.AssignedToOrderTotal)
            return true;

        if (campaign.DiscountType == DiscountType.AssignedToSkus)
        {
            foreach (var line in cart)
                if (await products.GetDiscountAppliedToProductAsync(line.ProductId, campaign.Id) != null)
                    return true;
        }

        if (campaign.DiscountType == DiscountType.AssignedToCategories)
        {
            var assigned = (await categories.GetCategoriesByAppliedDiscountAsync(campaign.Id)).Select(x => x.Id).ToHashSet();
            foreach (var line in cart)
            foreach (var mapping in await categories.GetProductCategoriesByProductIdAsync(line.ProductId))
            {
                var id = mapping.CategoryId;
                var seen = new HashSet<int>();
                while (id > 0 && seen.Add(id))
                {
                    if (assigned.Contains(id))
                        return true;
                    if (!campaign.AppliedToSubCategories)
                        break;
                    id = (await categories.GetCategoryByIdAsync(id))?.ParentCategoryId ?? 0;
                }
            }
        }

        return false;
    }
}
