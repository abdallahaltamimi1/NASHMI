# Phase 4 — NASHMI vouchers and discounts

The five campaigns are active in `NASHMI_Development`. Final acceptance passed for the authorized JORDAN5 offline checkout. The bilingual Offers page reads the current amounts, dates and activation state from native discount records. Its Copy Code action leaves the shopper in control of applying the code in the cart. [Offers](http://localhost:59580/offers) · [Native discount administration](http://localhost:59580/Admin/Discount/List)

## Campaigns

| Coupon | Benefit and scope | Eligibility and limit |
| --- | --- | --- |
| NASHMI10 | 10% off the eligible merchandise subtotal | Any eligible cart. Unlimited redemptions. |
| JORDAN5 | 5.000 JOD off the eligible merchandise subtotal | Any eligible cart. The native engine caps the discount at the subtotal. Unlimited redemptions. |
| JERSEY15 | 15% off Jerseys | Applies to lines in the Jerseys category only. Unlimited redemptions. |
| WELCOME10 | 10% off the eligible merchandise subtotal | Signed-in customer with no earlier pending, processing or completed order at this store. Cancelled orders are excluded. Maximum one redemption per registered customer through native usage history. |
| ROAD2030 | 20% off selected products | Native SKU assignments cover the 15 published products tagged with the existing 2030 collection at setup. Future membership changes can be reflected through Administration. Unlimited redemptions. |

Merchandise subtotal coupons exclude shipping and follow nopCommerce’s native gift-card restrictions. All five campaigns require a coupon code, have no configured expiration date and are non-cumulative. The requirement plugin stops cross-type stacking as well. If a customer has an active campaign code, they must remove it before entering another one. Price calculation rechecks the rule against saved codes. Administrators control activation, validity dates, amounts, usage limits, category and SKU assignments, and redemption history through Promotions → Discounts.

## Implementation

- Added `Source/src/Plugins/Nop.Plugin.DiscountRules.Nashmi/` and registered it in `Source/src/NopCommerce.sln` and the local `Nop.Web/App_Data/plugins.json`. The plugin uses nopCommerce’s `IDiscountRequirementRule` for first-order and coupon eligibility. The native engine still handles pricing, display totals, checkout calculations and usage history.
- Added `Views/NashmiOffers/Index.cshtml`, `Content/css/offers.css` and `Content/js/offers.js` inside the NASHMI theme. Updated `Views/Shared/_NashmiNavigation.cshtml` and the desktop navigation column count in `Content/css/campaign.css`. Added `Views/Shared/_DiscountBox.cshtml` to provide a link to Offers, localized feedback and an accessible remove label on the native cart form.
- `Verification/Phase4/configure.ps1` provisions native records in one SQL transaction, guarded for the local JOD database. A repeat run returned the same five discount IDs. The database contains five discounts, ten requirement rows, one category assignment, 15 SKU assignments, one first-order setting and 70 English or Arabic locale values inserted or updated. Keep each campaign’s `NASHMI Phase 4 | …` admin comment to keep it listed publicly.
- Temporary verification discounts and isolated cart items were cleared. The catalog snapshot hashes matched across all 60 products, four categories, stock, prices, attribute combinations and picture mappings. The Phase 3.2 hero, photography, Journey artwork, administration source and Visual Studio launch profile were preserved.

## Verification

| Check | Result |
| --- | --- |
| Debug and Release solution builds | Passed, with zero warnings and errors in the recorded runs. |
| Native coupon and totals checks | 30 passed. Tested valid, invalid, disabled, expired and exhausted coupons, removal, quantity changes, category and SKU eligibility, English and Arabic feedback, and stacking in both directions. |
| Estimated order totals | Native shipping estimation returned 119.000 JOD before JORDAN5 and 114.000 JOD after it. An oversized 50 JOD test coupon was capped to a 5.000 JOD subtotal, giving a 0.000 JOD quoted order total. |
| First-order and per-customer limits | WELCOME10 passed live for the signed-in eligible test customer and was rejected for a guest. Isolated service tests checked pending, processing, complete and cancelled prior orders and rejection after one native redemption. |
| Native administration | Verified the five edit screens, requirement panels, category and SKU assignment grids and usage history. Created an inactive discount, edited it from fixed value to percentage, and removed it through native admin endpoints. |
| Catalog and account regression | 242 passed, covering the catalog, categories, language selection, cart, wishlist, customer sign-in and administration. |
| End-to-end checkout | Passed after explicit approval for one local order. JORDAN5 carried a 5.000 JOD discount from the cart to the persisted order and native discount history. See final acceptance below. |
| Screenshots and browser checks | Unavailable. The browser connection reported “Local browser access is unavailable for this chat.” The Offers page, cart and admin were checked through HTTP. Rendered English and Arabic, mobile layout and clipboard behavior remain unverified. Phase 3.2’s Arabic and mobile visual checks and hero-animation recording limitations remain documented in its report. |

Logs and test scripts are in `Verification/Phase4/`.

## Final acceptance

Accepted the local terms for one test and placed order **#2** using the existing Check/Money Order method. Merchandise was 45.000 JOD and shipping was 0.000 JOD. JORDAN5 reduced the cart quote and persisted order to 40.000 JOD. The customer order details showed the discount, and the native discount history returned one record for order #2.

- Cancelled the order in native Administration. Payment stayed pending. Stock for the selected size moved from 10 to 9 on placement and returned to 10 on cancellation. The catalog snapshots taken before and after acceptance matched exactly, including prices and inventory across all 60 products.
- Retained the cancelled order and its audit entry. Native usage-limit queries exclude cancelled orders. The cancelled order contributed zero counted redemptions, and the same test customer successfully reapplied JORDAN5 and WELCOME10 afterward without submitting a second checkout. The test basket and saved codes were cleared.
- Disabled the native outgoing email task before checkout. The three test-order messages had no send attempts and were removed from the queue before restoring the task's original settings. The pre-existing queue matched its baseline at restoration.
- Confirmed all 242 storefront regression checks passed after cleanup. The five focused service cases passed, covering first-order status and the native per-customer usage limit.

### Plugin review

`Nop.Plugin.DiscountRules.Nashmi` implements `IDiscountRequirementRule` and returns a server-side eligibility decision. Native nopCommerce services still calculate discount amounts, taxes, shipping, cart and checkout totals, and persist discount usage. The plugin contains no separate pricing path.

Reviewed the public Offers route, the server-side eligibility checks and the administrative configuration endpoint. The live endpoint checks confirmed that anonymous visitors and registered shoppers cannot load the admin configuration and that the authorized admin's POST requires an antiforgery token. No security issues were identified in the reviewed plugin paths. This was a scoped code review and focused regression test. [ASP.NET Core antiforgery documentation](https://learn.microsoft.com/aspnet/core/security/anti-request-forgery?view=aspnetcore-10.0)

Acceptance evidence is in `Verification/Phase4/final-acceptance/`, including the sanitized checkout result and catalog hashes. Screenshots and the previously documented visual verification limits are unchanged.

## Rollback

1. To retire the offers while preserving any later redemption history, disable them through Promotions → Discounts.
2. The cancelled acceptance order leaves an audit record for JORDAN5. `Verification/Phase4/configure.ps1 -Rollback` refuses to remove a campaign with any usage history, including cancelled orders. Keep the audit record and retire the offers through Administration.
3. Restore the backed-up navigation, campaign stylesheet, plugin registration and solution from `Verification/Phase4/before/`, accounting for any changes made since this phase. Remove the new Offers page, stylesheet, script, cart partial and Phase 4 plugin source and output, then rebuild and restart the local store. The catalog needs no rollback.
