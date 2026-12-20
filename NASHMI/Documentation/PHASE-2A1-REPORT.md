# Phase 2A.1 — Approved homepage implementation

## Status

The homepage structure, native integrations and supplied jersey screenshots are implemented in the existing NASHMI theme. Final primary-logo packaging and visual acceptance remain blocked: the separate crowned Arabic logo is still missing and browser access is unavailable. The latest supplied-assets update below supersedes the original jersey-asset limitations.

Storefront: http://localhost:59580/  
Administration: http://localhost:59580/Admin

Open `C:\Projects\NASHMI\Source\src\NopCommerce.sln`, select **Debug | Any CPU**, startup project **Nop.Web**, launch profile **Nop.Web**, then press F5 or Ctrl+F5. The actual Visual Studio solution and startup project were checked; Ctrl+F5 launched the updated workspace Debug executable on 59580 only. Startup JSON is semantically unchanged.

## Implementation and comparison with the reference

| Approved section | Implementation / difference |
|---|---|
| Slim black utility bar | Native language controls, JOD display, order-history tracking and contact assistance links. With one published currency, a truthful JOD label is shown instead of a non-functional selector. Native multi-currency selector remains available if additional currencies are published. |
| White header | Arabic logo artwork visible in the supplied mockup, native product search, customer account/login/registration, wishlist and cart counters. Logo remains Arabic in both languages. |
| Black navigation | Home plus exactly four product-type slots: Jerseys, Sportswear, Footwear, Accessories. Home/current category highlight red; accessible mobile button controls the expandable links, including Escape behavior. |
| Cinematic hero | Three separately supplied jersey screenshots now replace the mockup jersey crop. Original PNGs are served unchanged, arranged with CSS silhouette clipping. Petra/wordmark retain reference crops. Slogan and golden Shop now remain live controls. Single static hero; no fake carousel controls or generated jerseys. |
| Four category cards | Four image-led dark cards with gold borders and localized labels. Images reuse art visible in the supplied reference. Routes use configured real category IDs; until the catalog exists, cards use native category-name search. No category/product records were invented. |
| Four journey collections | Separate History/Glory/Future/Identity story cards with gold/red/green/black treatments and reference-art detail. 2027/2030 remain ambitions. Links can bind to native product tags; search is the fallback. |
| Featured products | Native homepage product selection and ProductOverviewModel pricing, discounts, wishlist, cart, details and genuine ratings. Uses the native stock-message service, respecting configured stock visibility. An explicit empty state replaces the mockup's sample products/prices/reviews. |
| Gold Edition | Optional section deferred until selected genuine commemorative products exist; no fifth category or fake products created. |
| Store benefits | Neutral links for shipping policy, assistance, returns information and product questions. No shipping speed, return period, authenticity or quality guarantees were copied from the mockup. |
| Black footer | Reference Arabic logo artwork, live localized slogan, native footer menus/newsletter/copyright, flag-inspired decorative accents. Default social links are suppressed until the administrator verifies real destinations. |

This is responsive HTML/Razor/CSS with functional integrations, **not a whole-page screenshot**. The original reference file is shared by several bounded CSS crops for artwork only. Headline text, controls, cards, navigation, product data, footer and layout are separate live elements. Visible source jerseys retain the crest/Kelme artwork provided in the mockup, without claims of NASHMI licensing or official affiliation.

## Assets and unresolved inputs

- Supplied: combined homepage reference, 1199 x 1312 pixels; preserved byte-for-byte at `Brand/References/approved-homepage.png` and in the theme's Content/images directory. Written request preserved at `Brand/References/phase2a1-request.md`.
- Missing: original transparent crowned Arabic logo (preferably SVG or high-resolution PNG) and standalone category/collection/background photography. The three jersey screenshots have now been supplied and integrated; see the update below.
- The approved logo has **not** been replaced with a newly invented wordmark. Current logo display uses a bounded crop from the approved mockup. A clean standalone transparent/responsive/simplified asset package is **not delivered** without the original asset.
- The original mockup jersey group has been removed from the hero. Red 890 x 875, white 938 x 905 and black 890 x 886 supplied PNGs are now used directly; file hashes match their source files. Other reference crops remain limited by the combined mockup resolution. CSS clipping/overlap still requires browser visual review.
- Original native-resolution background artwork for all four journey cards is also absent. The current cards use lower-resolution art detail from the reference with live localized text.
- Added an original geometric Jordanian flag SVG: 1:2 proportions, three equal stripes, red triangle, white seven-pointed star entirely inside the triangle. No golden/red replacement star in the flag.
- Added a consistent small set of local SVG interface icons. These are UI assets, not replacement jerseys or a replacement approved brand mark.

## Native configuration and administration

Configuration changes were made through existing authenticated nopCommerce admin endpoints, with snapshots under `Verification/Phase2A1/`:

- Imported en/ar theme resources using Language/ImportXml.
- Created JOD through Currency/Create; set it as primary store and exchange-rate base currency using native currency actions. Rate is 1 for the base currency, not a claimed market exchange rate. There were no existing orders. Unpublished the installer USD currency; JOD is the only published currency, formatted to three decimals. No financial service/integration was added.
- Set the store name to Arabic **نشمي**, with appropriate title/description, through Store/Edit.
- Added native All settings keys for category/tag bindings and verified-social rendering.

Future bindings in Configuration > Settings > All settings:

- `nashmi.category.jerseys.id`, `.sportswear.id`, `.footwear.id`, `.accessories.id`: assign real published category IDs. Initial values are 0.
- `nashmi.collection.history.tagid`, `.glory.tagid`, `.future.tagid`, `.identity.tagid`: assign native product-tag IDs. Initial values are 0.
- `nashmi.social.verified`: remains False. Enter verified destinations in the native social settings before enabling it.

Categories are product types. Journey stories are collections/tags, not additional main categories. The newly approved future catalog is exactly **60 products: 15 Jerseys, 15 Sportswear, 15 Footwear, 15 Accessories**. Actual catalog creation remains Phase 2B.

The original administration dashboard source and capabilities remain intact. Hash checks found **zero administration source file changes**. Its normal product/category/customer/order/discount/settings pages were exercised. A full save/delete regression of every admin feature was not performed.

## Verification

| Check | Result |
|---|---|
| Final Debug build | PASS — 0 errors, 0 warnings in this incremental run. |
| Release build | PASS — 0 errors, 0 warnings in this incremental run. |
| Existing CS0108 VAT proxy warning | Source unchanged; previously documented, not emitted by these incremental builds. |
| Homepage | PASS — HTTP 200 and active NASHMI markup. |
| Logo/jersey source references | PASS for linked reference/crop markup and asset access only; exact visual/transparent-asset acceptance BLOCKED. |
| Four category cards/navigation slots | PASS — exactly four cards and four categories plus Home. |
| Four storytelling collections | PASS — four separate collection slots. |
| Dynamic products / empty state | PASS for empty state; no fabricated product records, prices, ratings or stock. Populated catalog interactions not tested. |
| Arabic/English | PASS for native ar/RTL and en/LTR attributes, localized category labels, buttons and slogans. Long-tail native strings/editable topics still need content review. |
| Customer login/registration | PASS — existing customer login, invalid-form validation, successful standard registration using one new clearly marked local test account. |
| Existing administrator authentication | PASS — original credentials reached native dashboard. No reset/change. |
| Admin source/CSS isolation | PASS — zero source hash changes and no custom theme CSS in admin response. |
| Product/category/customer/order/discount/settings pages | PASS — native page accessibility. |
| Search/cart/wishlist | PASS — native HTTP routes. |
| Checkout | PASS for empty-cart redirect to /cart; no purchase/payment transaction attempted. |
| JOD / SQL | PASS — localhost, NASHMI_Development, Windows Authentication; JOD visible and configured as primary. |
| Linked assets and category/collection fallback links | PASS — homepage assets and all new icons served; all eight native search fallback links returned 200. |
| Menu JavaScript syntax | PASS — node --check. Browser interaction remains unexecuted. |
| Database schema | PASS — table/column fingerprint matches original verification baseline; no new tables, columns or migrations. |
| Visual Studio / launch URL | PASS — workspace solution, Nop.Web, Debug executable, 59580 only; startup settings unchanged. |
| Actual desktop/laptop/tablet/mobile layouts and overflow | BLOCKED — local browser access unavailable. CSS implemented but visual correctness not claimed. |
| Browser console / keyboard interaction / screenshots | UNEXECUTED — local browser access unavailable for this chat. No screenshots fabricated. |
| Pixel comparison with approved mockup | UNEXECUTED — requires actual browser screenshots and standalone original assets. Structural comparison is provided above. |

All **42 scripted checks passed**. Source/link checks are not counted as visual passes. Results and build logs: `Verification/Phase2A1/http-results.json`, `debug-build-final.log`, `release-build.log`, `summary.json`. Test credentials remain excluded from source control and are not reproduced in this report.

## Created and modified files

The existing theme was updated in place. Exact manifest: `Verification/Phase2A1/theme-changes.json` (28 created, 5 modified).

Modified theme files:

- `Views/Home/Index.cshtml`
- `Views/Shared/_Header.cshtml`
- `Views/Shared/Head.cshtml`
- `Views/Shared/Components/Logo/Default.cshtml`
- `Views/Shared/Components/Footer/Default.cshtml`

Created theme files:

- `Content/css/approved.css`, `Content/js/approved.js`
- `Content/images/approved-homepage.png`, `jordan-flag.svg`, and 13 local SVG UI icons under `Content/images/icons/`
- `Localization/en-approved.xml`, `ar-approved.xml`
- `Views/Shared/_Root.cshtml`, `_NashmiNavigation.cshtml`, `_NashmiCategoryItems.cshtml`, `_NashmiCollections.cshtml`, `_ProductBox.cshtml`
- `Views/Shared/Components/CurrencySelector/Default.cshtml`
- `Views/Shared/Components/FooterMenu/Default.cshtml`, `_FooterItem.cshtml`
- `Views/Shared/Components/HomepageProducts/Default.cshtml`

Also created reference copies in Brand/References, verification scripts/snapshots/logs under Verification/Phase2A1, and this report; updated DECISION-LOG.md, BRAND-GUIDELINES.md and ASSET-INVENTORY.md. No nopCommerce core/admin source, authentication code or startup settings were changed. DefaultClean/Joy, unrelated projects and original Downloads source were not edited. No commits, pushes or deployment.

## Rollback

1. Stop the NASHMI application in Visual Studio.
2. Preserve the current NASHMI theme folder as a new backup, then restore its previous contents from `Verification/Phase2A1/theme-before`. Preserve/remove the newly created files according to theme-changes.json so that new overrides do not remain active. The backup was taken before this phase.
3. Restore previous store metadata using native Store administration and `store-before.json`. Previous language exports are `language-1-before.xml` and `language-2-before.xml`; import them through Languages if needed. New unused theme resource keys can remain safely.
4. To restore the previous development currency configuration, use native Currency administration: republish USD and restore primary store/exchange-rate currency to USD (previous ID 1), then unpublish JOD. The currency snapshot is `currencies-before.json`. Do not delete/recreate the database. This rollback is for the current empty development catalog; review any subsequently created catalog/orders before currency changes.
5. Leave or restore the All settings merchandising IDs as appropriate. They are inert when the previous theme overrides are restored. Keep social rendering disabled unless destinations are verified.
6. Build the solution in Debug and start Nop.Web at http://localhost:59580/.

Implementation stops here pending the separate primary-logo file and visual acceptance. Phase 2B is not authorized by this report.


## Supplied-assets integration update

The user supplied three jersey screenshots and nashamafanmark.pdf after the initial Phase 2A.1 report. This update continues Phase 2A.1 only.

### Received and preserved

| Asset | Reference location | Finding |
|---|---|---|
| Red jersey screenshot | Brand/References/Jerseys/jordan-red.png | 890 x 875; exact source bytes preserved. |
| White jersey screenshot | Brand/References/Jerseys/jordan-white.png | 938 x 905; exact source bytes preserved. |
| Black jersey screenshot | Brand/References/Jerseys/jordan-black.png | 890 x 886; exact source bytes preserved. |
| Fan-mark PDF | Brand/References/nashamafanmark.pdf | One 1920 x 1080 pt page; red Nashama fan-mark artwork. It is not the crowned نشمي primary logo. Original unchanged. |

The PDF was inspected with pdfinfo and rendered with pdftoppm; preview is Verification/Phase2A1/supplied-assets/fanmark-preview.png. It contains artwork, not an authorization to change project scope. Retained as the secondary reference described in the master brief, subject to its existing usage-permission condition. It was not substituted for the approved primary logo or applied to the official jersey designs.

### Storefront changes

- Home/Index.cshtml now renders the white, black and red source images individually in the hero, preserving crest/manufacturer/garment artwork. No generative edits or recoloring.
- Theme copies reside in Content/images/jerseys/jordan-white.png, jordan-black.png and jordan-red.png. SHA-256 checks match each source and archived copy; see hash-results.json.
- The Jerseys category uses the supplied white jersey image. Other category/reference backgrounds remain unchanged.
- approved.css adds responsive positioning and CSS silhouette clipping around the screenshot backgrounds. The files themselves have not been background-removed or edited. Clipping and overlap have not been visually verified in a browser; edge refinements may be necessary.
- Added native localized image descriptions through Localization/en-jerseys.xml and ar-jerseys.xml and imported them via Language/ImportXml.
- No catalog products were created; these are promotional reference images, not purchasable product records.

### Latest checks

- Release and Debug solution builds: PASS, zero errors and zero warnings in these incremental runs. Logs under Verification/Phase2A1/supplied-assets/. Existing CS0108 source remains unchanged.
- Eleven focused checks: PASS, covering all three image URLs, English/Arabic homepage rendering, removal of the old mockup jersey group, category image, honest empty catalog, existing administrator sign-in/CSS isolation and product/category admin pages. Results: http-results.json. These checks supplement the initial 42 checks; they do not repeat the initial full suite or claim visual correctness.
- Source-image hashes: all three archived/theme copies match the supplied files. Original PDF also matches the archived copy.
- Administration source: zero changed files compared with the Phase 2A.1 baseline.
- Visual Studio Ctrl+F5: starts the workspace Debug executable on port 59580; no 59579 listener.
- Browser screenshots, desktop/mobile appearance, clipping quality, actual no-overflow behavior and console inspection: UNEXECUTED; browser access remains unavailable. The supplied screenshots and PDF preview are references, not screenshots of the running application.

### Remaining input and rollback

The separate crowned Arabic primary logo remains missing. The PDF does not resolve that asset requirement. Current primary-logo presentation still uses approved-mockup pixels; no substitute was invented.

To undo only this integration, stop the app and restore Views/Home/Index.cshtml from Index-before.cshtml, Content/css/approved.css from approved-before.css and Views/Shared/_NashmiCategoryItems.cshtml from CategoryItems-before.cshtml in Verification/Phase2A1/supplied-assets. Keep the received references archived; unused new images/resources can remain safely. Rebuild the Debug solution and run Nop.Web. No database recreation or administrator changes are required.
