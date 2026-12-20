using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Core;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Discounts;
using Nop.Services.Catalog;
using Nop.Services.Discounts;
using Nop.Services.Localization;
using Nop.Web.Factories;
using Nop.Web.Models.Catalog;

namespace Nop.Web.Controllers;

public sealed class NashmiCatalogController(
    IProductService products,
    IProductAttributeService attributes,
    ISpecificationAttributeService specifications,
    ICategoryService categories,
    IDiscountService discounts,
    ILocalizationService localization,
    IProductModelFactory productModels,
    IStoreContext storeContext,
    IWorkContext workContext,
    CatalogSettings catalogSettings) : BasePublicController
{
    private const int PageSize = 15;

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] NashmiCatalogFilter filter, CancellationToken cancellationToken)
    {
        var language = await workContext.GetWorkingLanguageAsync();
        var currency = await workContext.GetWorkingCurrencyAsync();
        var colors = await ReadColorsAsync(language.Id);
        var choices = colors.OrderBy(pair => pair.Value.Label, StringComparer.CurrentCultureIgnoreCase)
            .Select(pair => new SelectListItem(pair.Value.Label, pair.Key)).ToList();
        var results = new CatalogProductsModel();
        var hasColor = !string.IsNullOrWhiteSpace(filter.Color);
        var priceSort = filter.Sort is ProductSortingEnum.PriceAsc or ProductSortingEnum.PriceDesc;
        var color = hasColor ? colors.GetValueOrDefault(filter.Color) : default;

        if (!ModelState.IsValid || filter.MinPrice > filter.MaxPrice || (hasColor && color.Options == null) ||
            (filter.Sort != ProductSortingEnum.Position && !priceSort))
        {
            return View(new NashmiCatalogModel(filter, choices, currency.CurrencyCode, results,
                new Dictionary<int, string[]>(), true));
        }

        var store = await storeContext.GetCurrentStoreAsync();
        var customer = await workContext.GetCurrentCustomerAsync();
        var matches = (await products.SearchProductsAsync(storeId: store.Id, visibleIndividuallyOnly: true,
            keywords: filter.Q?.Trim(), searchManufacturerPartNumber: false, searchSku: false,
            languageId: language.Id, filteredSpecOptions: color.Options)).ToList();

        if (filter.InStock)
        {
            var inStock = new List<Product>();
            foreach (var product in matches)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (await IsInStockAsync(product))
                    inStock.Add(product);
            }
            matches = inStock;
        }

        // Use the same final, tax-adjusted, working-currency price displayed in the native product card.
        Dictionary<int, ProductPriceModel> prices = null;
        if (priceSort || filter.MinPrice.HasValue || filter.MaxPrice.HasValue || filter.Discounted)
        {
            prices = (await productModels.PrepareProductOverviewModelsAsync(matches, preparePictureModel: false))
                .ToDictionary(product => product.Id, product => product.ProductPrice);
        }

        if (filter.MinPrice.HasValue || filter.MaxPrice.HasValue)
        {
            matches.RemoveAll(product => prices[product.Id].PriceValue is not decimal price ||
                price < filter.MinPrice || price > filter.MaxPrice);
        }

        Dictionary<int, string[]> coupons = null;
        if (filter.Discounted)
        {
            coupons = await ReadPublicCouponsAsync(matches, customer, cancellationToken);
            matches.RemoveAll(product => prices[product.Id].PriceValue is not decimal price ||
                !(prices[product.Id].OldPriceValue > price || coupons.ContainsKey(product.Id)));
        }

        if (priceSort)
        {
            var sorted = matches.OrderBy(product => prices[product.Id].PriceValue == null);
            sorted = filter.Sort == ProductSortingEnum.PriceAsc
                ? sorted.ThenBy(product => prices[product.Id].PriceValue)
                : sorted.ThenByDescending(product => prices[product.Id].PriceValue);
            matches = sorted.ThenBy(product => product.Id).ToList();
        }

        var lastPage = Math.Max(1, (matches.Count + PageSize - 1) / PageSize);
        var page = new PagedList<Product>(matches, Math.Clamp(filter.PageNumber, 1, lastPage) - 1, PageSize);
        results.LoadPagedList(page);
        results.Products = (await productModels.PrepareProductOverviewModelsAsync(page, preparePriceModel: prices == null)).ToList();
        if (prices != null)
        {
            foreach (var product in results.Products)
                product.ProductPrice = prices[product.Id];
        }

        coupons ??= await ReadPublicCouponsAsync(page, customer, cancellationToken);
        return View(new NashmiCatalogModel(filter, choices, currency.CurrencyCode, results, coupons, false));
    }

    private async Task<Dictionary<string, (string Label, List<SpecificationAttributeOption> Options)>> ReadColorsAsync(int languageId)
    {
        var colors = new Dictionary<string, (string Label, List<SpecificationAttributeOption> Options)>(StringComparer.OrdinalIgnoreCase);
        var specification = (await specifications.GetAllSpecificationAttributesAsync()).FirstOrDefault(item =>
            string.Equals(item.Name, "Color", StringComparison.OrdinalIgnoreCase));
        if (specification == null)
            return colors;

        foreach (var option in await specifications.GetSpecificationAttributeOptionsBySpecificationAttributeAsync(specification.Id))
        {
            var names = option.Name.Split('/', StringSplitOptions.TrimEntries);
            var translated = (await localization.GetLocalizedAsync(option, item => item.Name, languageId))
                .Split('/', StringSplitOptions.TrimEntries);
            for (var index = 0; index < names.Length; index++)
            {
                var name = names[index];
                if (name.Length == 0)
                    continue;
                if (!colors.TryGetValue(name, out var entry))
                {
                    entry = (names.Length == translated.Length ? translated[index] : name, []);
                    colors.Add(name, entry);
                }
                entry.Options.Add(option);
            }
        }
        return colors;
    }

    private async Task<bool> IsInStockAsync(Product product)
    {
        if (product.ProductType != ProductType.SimpleProduct || product.DisableBuyButton || product.CallForPrice ||
            (product.AvailableForPreOrder && (!product.PreOrderAvailabilityStartDateTimeUtc.HasValue ||
                product.PreOrderAvailabilityStartDateTimeUtc.Value >= DateTime.UtcNow)))
            return false;

        var minimum = Math.Max(1, product.OrderMinimumQuantity);
        var allowed = products.ParseAllowedQuantities(product);
        if (allowed.Length > 0)
            minimum = allowed.Where(quantity => quantity >= minimum).DefaultIfEmpty(int.MaxValue).Min();
        if (minimum > product.OrderMaximumQuantity)
            return false;

        return product.ManageInventoryMethod switch
        {
            ManageInventoryMethod.ManageStock => await products.GetTotalStockQuantityAsync(product) >= minimum,
            ManageInventoryMethod.ManageStockByAttributes => (await attributes.GetAllProductAttributeCombinationsAsync(product.Id))
                .Any(combination => combination.StockQuantity >= minimum),
            _ => true
        };
    }

    private async Task<Dictionary<int, string[]>> ReadPublicCouponsAsync(IList<Product> scope, Customer customer,
        CancellationToken cancellationToken)
    {
        var matches = new Dictionary<int, string[]>();
        if (catalogSettings.IgnoreDiscounts || scope.Count == 0)
            return matches;

        // This is the same publication marker used on the Offers page. Eligibility and totals remain cart decisions.
        var publicOffers = (await discounts.GetAllDiscountsAsync()).Where(discount =>
            discount.DiscountType is DiscountType.AssignedToSkus or DiscountType.AssignedToCategories &&
            discount.RequiresCouponCode && !string.IsNullOrWhiteSpace(discount.CouponCode) &&
            discount.AdminComment?.StartsWith("NASHMI Phase 4 | ", StringComparison.Ordinal) == true &&
            (discount.UsePercentage ? discount.DiscountPercentage : discount.DiscountAmount) > 0).ToArray();
        var skuOffers = publicOffers.Where(offer => offer.DiscountType == DiscountType.AssignedToSkus).ToArray();
        var categoryOffers = new List<(string Code, HashSet<int> Categories)>();
        foreach (var offer in publicOffers.Where(offer => offer.DiscountType == DiscountType.AssignedToCategories))
            categoryOffers.Add((offer.CouponCode, (await categories.GetAppliedCategoryIdsAsync(offer, customer)).ToHashSet()));

        var categoryIds = categoryOffers.Count == 0 ? null : await categories.GetProductCategoryIdsAsync(scope.Select(p => p.Id).ToArray());
        foreach (var product in scope)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var codes = new List<string>();
            if (categoryIds != null && categoryIds.TryGetValue(product.Id, out var assigned))
                codes.AddRange(categoryOffers.Where(offer => assigned.Any(offer.Categories.Contains)).Select(offer => offer.Code));
            if (skuOffers.Length > 0)
            {
                var applied = (await discounts.GetAppliedDiscountsAsync(product)).Select(offer => offer.Id).ToHashSet();
                codes.AddRange(skuOffers.Where(offer => applied.Contains(offer.Id)).Select(offer => offer.CouponCode));
            }
            if (codes.Count > 0)
                matches.Add(product.Id, codes.Distinct(StringComparer.OrdinalIgnoreCase).ToArray());
        }
        return matches;
    }
}
