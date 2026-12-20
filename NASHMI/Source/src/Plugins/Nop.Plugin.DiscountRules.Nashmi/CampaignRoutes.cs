using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Core.Domain.Localization;
using Nop.Core.Infrastructure;
using Nop.Data;
using Nop.Web.Framework;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Plugin.DiscountRules.Nashmi;

public sealed class CampaignRoutes : IRouteProvider
{
    public int Priority => 0;

    public void RegisterRoutes(IEndpointRouteBuilder endpoints)
    {
        var language = DataSettingsManager.IsDatabaseInstalled() &&
            EngineContext.Current.Resolve<LocalizationSettings>().SeoFriendlyUrlsForLanguagesEnabled
            ? $"{{{NopRoutingDefaults.RouteValue.Language}:maxlength(2):{NopRoutingDefaults.LanguageParameterTransformer}=}}/"
            : "";
        endpoints.MapControllerRoute("NashmiOffers", $"{language}offers",
            new { controller = "NashmiOffers", action = "Index" });
        endpoints.MapControllerRoute("NashmiDiscountRequirement", "Admin/NashmiCampaignRequirement/Configure",
            new { area = AreaNames.ADMIN, controller = "NashmiCampaignRequirement", action = "Configure" });
    }
}
