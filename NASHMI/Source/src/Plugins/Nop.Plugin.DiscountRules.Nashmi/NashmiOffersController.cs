using Microsoft.AspNetCore.Mvc;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.DiscountRules.Nashmi;

[CheckAccessPublicStore]
[CheckAccessClosedStore]
public sealed class NashmiOffersController : BasePluginController
{
    [HttpGet]
    public IActionResult Index() => View("~/Themes/NASHMI/Views/NashmiOffers/Index.cshtml");
}
