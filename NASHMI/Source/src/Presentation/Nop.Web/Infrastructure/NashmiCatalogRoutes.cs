using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Web.Infrastructure;

public sealed class NashmiCatalogRoutes : BaseRouteProvider, IRouteProvider
{
    public const string AllProducts = "NashmiAllProducts";
    public int Priority => 0;

    public void RegisterRoutes(IEndpointRouteBuilder endpoints)
    {
        var language = GetLanguageRoutePattern();
        endpoints.MapControllerRoute(AllProducts, $"{language}/products",
            new { controller = "NashmiCatalog", action = "Index" });
    }
}
