using System.ComponentModel.DataAnnotations;

namespace Nop.Plugin.Widgets.NashmiAI;

public sealed record AssistantQuery(
    [StringLength(240)] string Query,
    [StringLength(2)] string Language,
    [Range(1, int.MaxValue)] int? CategoryId,
    [MaxLength(4)] int[] ProductIds,
    [StringLength(24)] string Size,
    [Range(typeof(decimal), "0", "10000")] decimal? MaxBudgetJod,
    [StringLength(32)] string CouponCode,
    bool UseAi = true,
    bool Storefront = false);

public sealed record VariantFact(string Size, string SizeLabel, string Availability, int? StockQuantity,
    decimal PriceJod, decimal UnitDiscountJod, int? AttributeMappingId = null, int? AttributeValueId = null);

public sealed record ProductFact(int Id, string Name, string Url, IReadOnlyList<VariantFact> Variants,
    string ImageUrl = null, string CartUrl = null);
public sealed record VoucherFact(string Code, string Status, string Message, decimal? Percentage = null,
    decimal? AmountJod = null);
public sealed record RankingCandidate(int Id, string Name, string Category);
public sealed record RankResult(string Status, IReadOnlyList<int> Ids, long? ElapsedMs = null, long? LoadMs = null);

public interface IProductRanker
{
    Task<bool> IsLocalModelAsync(string model, CancellationToken cancellationToken);
    Task<RankResult> RankAsync(string model, string query, IReadOnlyList<RankingCandidate> candidates,
        CancellationToken cancellationToken);
}
