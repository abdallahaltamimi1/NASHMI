using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Core.Domain.Catalog;

namespace Nop.Web.Models.Catalog;

public sealed class NashmiCatalogFilter
{
    [StringLength(100)]
    public string Q { get; set; }

    [StringLength(40)]
    public string Color { get; set; }

    [Range(typeof(decimal), "0", "1000000")]
    public decimal? MinPrice { get; set; }

    [Range(typeof(decimal), "0", "1000000")]
    public decimal? MaxPrice { get; set; }

    public bool InStock { get; set; }
    public bool Discounted { get; set; }
    public ProductSortingEnum Sort { get; set; }
    public int PageNumber { get; set; } = 1;
}

public sealed record NashmiCatalogModel(
    NashmiCatalogFilter Filter,
    IList<SelectListItem> Colors,
    string CurrencyCode,
    CatalogProductsModel Results,
    IReadOnlyDictionary<int, string[]> Coupons,
    bool InvalidFilters);
