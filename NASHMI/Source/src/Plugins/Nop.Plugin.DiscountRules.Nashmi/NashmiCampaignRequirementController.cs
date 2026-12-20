using Microsoft.AspNetCore.Mvc;
using Nop.Core.Domain.Discounts;
using Nop.Services.Discounts;
using Nop.Services.Security;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.DiscountRules.Nashmi;

[Area(AreaNames.ADMIN)]
[AuthorizeAdmin]
[AutoValidateAntiforgeryToken]
public sealed class NashmiCampaignRequirementController(IDiscountService discounts) : BasePluginController
{
    [HttpGet]
    [CheckPermission(StandardPermission.Promotions.DISCOUNTS_VIEW)]
    public async Task<IActionResult> Configure(int discountId, int? discountRequirementId)
    {
        var discount = await discounts.GetDiscountByIdAsync(discountId);
        if (discount == null || discount.AdminComment?.StartsWith(CampaignRequirement.PublicMarker, StringComparison.Ordinal) != true)
            return Content("This rule is available for NASHMI campaigns created by the Phase 4 configuration.");

        if (discountRequirementId.HasValue)
        {
            var description = discount.AdminComment == CampaignRequirement.WelcomeMarker
                ? "One active campaign code per cart. A signed-in customer must have no previous non-cancelled orders in this store."
                : "One active campaign code per cart. Category and product assignments are checked when the coupon is entered.";
            return Content(description);
        }

        var url = Url.RouteUrl("NashmiDiscountRequirement");
        var html = $$"""
            <button type="button" class="btn btn-primary" id="add-nashmi-campaign-rule">Add NASHMI eligibility rule</button>
            <p role="status" id="nashmi-campaign-rule-status"></p>
            <script>
              $("#add-nashmi-campaign-rule").one("click", function () {
                var data = { discountId: {{discountId}} };
                addAntiForgeryToken(data);
                $.post("{{url}}", data)
                  .done(function (result) {
                    $("#discountRequirementContainer").trigger("nopnewdiscountruleadded", [result.NewRequirementId]);
                  })
                  .fail(function () { $("#nashmi-campaign-rule-status").text("The rule could not be saved. Reload and try again."); });
              });
            </script>
            """;
        return Content(html, "text/html");
    }

    [HttpPost]
    [CheckPermission(StandardPermission.Promotions.DISCOUNTS_CREATE_EDIT_DELETE)]
    public async Task<IActionResult> Configure(int discountId)
    {
        var discount = await discounts.GetDiscountByIdAsync(discountId);
        if (discount == null || discount.AdminComment?.StartsWith(CampaignRequirement.PublicMarker, StringComparison.Ordinal) != true)
            return NotFound();

        var requirements = await discounts.GetAllDiscountRequirementsAsync(discount.Id);
        var existing = requirements.FirstOrDefault(rule => rule.DiscountRequirementRuleSystemName == CampaignRequirement.SystemName);
        if (existing != null)
            return Ok(new { NewRequirementId = existing.Id });

        var requirement = new DiscountRequirement
        {
            DiscountId = discount.Id,
            DiscountRequirementRuleSystemName = CampaignRequirement.SystemName
        };
        await discounts.InsertDiscountRequirementAsync(requirement);
        return Ok(new { NewRequirementId = requirement.Id });
    }
}
