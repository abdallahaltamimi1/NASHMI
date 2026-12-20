using System.Globalization;
using System.Text.RegularExpressions;
using Nop.Core;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Directory;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Stores;
using Nop.Services.Catalog;
using Nop.Services.Directory;
using Nop.Services.Localization;
using Nop.Services.Orders;
using Nop.Services.Security;
using Nop.Services.Tax;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Plugin.Widgets.NashmiAI;

public sealed partial class CatalogReader(
    IProductService products,
    ICategoryService categories,
    IProductAttributeService attributes,
    IProductAttributeParser parser,
    IShoppingCartService carts,
    ILocalizationService localization,
    IPermissionService permissions,
    ITaxService taxes,
    ICurrencyService currencies,
    CurrencySettings currencySettings,
    INopUrlHelper urls)
{
    private const int MaximumCatalogSize = 120;

    [GeneratedRegex(@"[\p{L}\p{Nd}]+")]
    private static partial Regex Terms();

    public async Task<IReadOnlyList<(ProductFact Fact, RankingCandidate Candidate)>> ReadAsync(
        AssistantQuery query, Customer customer, Store store, int languageId, CancellationToken cancellationToken)
        => await ReadAsync(query, customer, store, languageId, null, cancellationToken);

    internal async Task<IReadOnlyList<(ProductFact Fact, RankingCandidate Candidate)>> ReadAsync(
        AssistantQuery query, Customer customer, Store store, int languageId, ShoppingIntent intent, CancellationToken cancellationToken)
    {
        var result = new List<(ProductFact, RankingCandidate)>();
        if (!await permissions.AuthorizeAsync(StandardPermission.PublicStore.DISPLAY_PRICES, customer))
            return result;

        var primary = await currencies.GetCurrencyByIdAsync(currencySettings.PrimaryStoreCurrencyId);
        var jod = await currencies.GetCurrencyByCodeAsync("JOD");
        if (primary == null || jod == null)
            return result;

        var requestedIds = query.ProductIds ?? [];
        var catalog = await products.SearchProductsAsync(storeId: store.Id, pageSize: MaximumCatalogSize,
            categoryIds: query.CategoryId is int categoryId ? [categoryId] : null,
            productType: ProductType.SimpleProduct, visibleIndividuallyOnly: true, languageId: languageId);
        var now = DateTime.UtcNow;
        var search = Terms().Matches(ShoppingIntent.Normalize(query.Query ?? "")).Select(match => match.Value)
            .Where(term => intent == null || term.Length > 2).Distinct().ToArray();
        var matches = new List<(Product Product, string Name, string Categories, int Score)>();
        var categoryNames = new Dictionary<int, string>();
        foreach (var product in catalog)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if ((requestedIds.Length != 0 && !requestedIds.Contains(product.Id)) ||
                product.CallForPrice || product.CustomerEntersPrice || product.IsRental || product.IsGiftCard ||
                product.DisableBuyButton || product.AvailableStartDateTimeUtc > now || product.AvailableEndDateTimeUtc < now)
                continue;

            var name = await localization.GetLocalizedAsync(product, value => value.Name, languageId);
            var groups = new List<string>();
            foreach (var mapping in await categories.GetProductCategoriesByProductIdAsync(product.Id))
            {
                if (!categoryNames.TryGetValue(mapping.CategoryId, out var group))
                {
                    var category = await categories.GetCategoryByIdAsync(mapping.CategoryId);
                    group = category == null ? "" : $"{await localization.GetLocalizedAsync(category, value => value.Name, languageId)} {category.Name}";
                    categoryNames[mapping.CategoryId] = group;
                }
                groups.Add(group);
            }

            var categoryText = string.Join(" ", groups);
            var names = ShoppingIntent.Normalize($"{name} {product.Name} {product.Sku}");
            var groupTerms = ShoppingIntent.Normalize(categoryText);
            if (intent != null && (!intent.MatchesCategory(groupTerms) || !intent.MatchesKind(names) || !intent.MatchesBrand(names) ||
                !intent.MatchesColors(names, ShoppingIntent.Normalize(product.ShortDescription ?? ""))))
                continue;
            var score = search.Sum(term => names.Contains(term, StringComparison.Ordinal) ? 3 :
                groupTerms.Contains(term, StringComparison.Ordinal) ? 1 : 0);
            matches.Add((product, name, categoryText, score));
        }

        var sorted = requestedIds.Length != 0
            ? matches.OrderBy(item => Array.IndexOf(requestedIds, item.Product.Id))
            : matches.OrderByDescending(item => item.Score);
        foreach (var match in sorted)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (result.Count == 8)
                break;

            var product = match.Product;
            var link = await urls.RouteGenericUrlAsync(product, languageId: languageId);
            if (string.IsNullOrEmpty(link) || link[0] != '/' || link.StartsWith("//") || link.Contains('\\'))
                continue;

            var variants = await ReadVariantsAsync(product, query, customer, store, languageId, primary, jod);
            if (intent?.DiscountOnly == true)
                variants.RemoveAll(variant => variant.UnitDiscountJod <= 0);
            if (query.Storefront && !variants.Any(variant => variant.Availability is "available" or "backorder"))
                continue;
            if (variants.Count != 0)
                result.Add((new ProductFact(product.Id, match.Name, link, variants),
                    new RankingCandidate(product.Id, match.Name, match.Categories)));
        }

        return result;
    }

    private async Task<List<VariantFact>> ReadVariantsAsync(Product product, AssistantQuery query, Customer customer,
        Store store, int languageId, Currency primary, Currency jod)
    {
        var result = new List<VariantFact>();
        var mappings = await attributes.GetProductAttributeMappingsByProductIdAsync(product.Id);
        if (mappings.Count == 0)
        {
            if (query.Size == null && product.ManageInventoryMethod != ManageInventoryMethod.ManageStockByAttributes)
            {
                int? quantity = product.ManageInventoryMethod == ManageInventoryMethod.ManageStock
                    ? await products.GetTotalStockQuantityAsync(product)
                    : null;
                var variant = await ReadVariantAsync(product, customer, store, primary, jod, "", null, null, quantity, query);
                if (variant != null)
                    result.Add(variant);
            }

            return result;
        }

        // This catalog uses a single size selector. A partial configuration must never be quoted as purchasable.
        if (mappings.Count != 1)
            return result;

        var mapping = mappings[0];
        var attribute = await attributes.GetProductAttributeByIdAsync(mapping.ProductAttributeId);
        if (attribute == null || ShoppingIntent.Normalize(attribute.Name) is not ("size" or "المقاس" or "مقاس"))
            return result;

        var combinations = await attributes.GetAllProductAttributeCombinationsAsync(product.Id);
        var sizes = await attributes.GetProductAttributeValuesAsync(mapping.Id);
        foreach (var size in sizes.Take(24))
        {
            var label = await localization.GetLocalizedAsync(size, value => value.Name, languageId);
            if (query.Size != null && ShoppingIntent.Normalize(query.Size) != ShoppingIntent.Normalize(size.Name) &&
                ShoppingIntent.Normalize(query.Size) != ShoppingIntent.Normalize(label))
                continue;

            var xml = parser.AddProductAttribute("", mapping, size.Id.ToString(CultureInfo.InvariantCulture));
            var combination = await parser.FindProductAttributeCombinationAsync(product, xml, ignoreNonCombinableAttributes: true);
            if (combination == null && (product.AllowAddingOnlyExistingAttributeCombinations ||
                product.ManageInventoryMethod == ManageInventoryMethod.ManageStockByAttributes || combinations.Count > 0))
                continue;

            int? quantity = product.ManageInventoryMethod switch
            {
                ManageInventoryMethod.ManageStockByAttributes => combination?.StockQuantity,
                ManageInventoryMethod.ManageStock => await products.GetTotalStockQuantityAsync(product),
                _ => null
            };
            var variant = await ReadVariantAsync(product, customer, store, primary, jod, xml, size.Name, label, quantity, query);
            if (variant != null)
                result.Add(variant with { AttributeMappingId = mapping.Id, AttributeValueId = size.Id });
        }

        return result;
    }

    private async Task<VariantFact> ReadVariantAsync(Product product, Customer customer, Store store, Currency primary,
        Currency jod, string xml, string size, string label, int? quantity, AssistantQuery query)
    {
        var warnings = await carts.GetShoppingCartItemWarningsAsync(customer, ShoppingCartType.ShoppingCart,
            product, store.Id, xml, 0, quantity: 1, addRequiredProducts: false);
        var status = warnings.Count > 0 ? "unavailable" : quantity <= 0 ? "backorder" : "available";
        if ((query.MaxBudgetJod.HasValue || (query.Size != null && query.ProductIds is not { Length: > 0 })) && status != "available")
            return null;

        var (unit, _, _) = await carts.GetUnitPriceAsync(product, customer, store, ShoppingCartType.ShoppingCart,
            1, xml, 0, null, null, true);
        var (regular, _, _) = await carts.GetUnitPriceAsync(product, customer, store, ShoppingCartType.ShoppingCart,
            1, xml, 0, null, null, false);
        var price = await InJodAsync(unit, product, customer, primary, jod);
        if (query.MaxBudgetJod is decimal budget && price > budget)
            return null;

        var original = await InJodAsync(regular, product, customer, primary, jod);
        var publicQuantity = product.DisplayStockAvailability && product.DisplayStockQuantity ? quantity : null;
        return new VariantFact(size, label, status, publicQuantity, price, Math.Max(0, original - price));
    }

    private async Task<decimal> InJodAsync(decimal price, Product product, Customer customer, Currency primary, Currency jod)
    {
        var (withTaxContext, _) = await taxes.GetProductPriceAsync(product, price, customer);
        return await currencies.ConvertCurrencyAsync(withTaxContext, primary, jod);
    }

}
