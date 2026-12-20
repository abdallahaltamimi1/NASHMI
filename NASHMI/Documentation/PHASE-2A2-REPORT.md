# Phase 2A.2 — Homepage visual refinement

## Status

Implemented the source/layout refinements and integrated the newly supplied artwork sheet on 2026-12-18. The logo area already contains transparency, and the sheet supplies text-free stadium/Petra and four journey scenes. These assets are now consumed directly without regeneration. Final visual acceptance remains BLOCKED because browser access is unavailable. See the latest supplied-artwork update below; it supersedes the earlier logo/background asset gaps.

The application is running at http://localhost:59580/ with administration at http://localhost:59580/Admin. No Phase 2B/catalog work has started.

## Improvements implemented

- Header: consistent grid columns, larger search target, aligned account/wishlist/cart controls, visible registration/logout sublinks and explicit tablet/mobile layouts.
- Navigation: full-width black bar, constrained inner links, original four approved product-type slots plus Home; native routes and existing mobile toggle preserved.
- Hero: removed the old polygon clipping and text-bearing mockup background/wordmark rectangles. Complete source-image canvases now fit inside the hero with top/bottom clearance. Added CSS lighting/depth treatment, original flag and retained live gold slogan/Shop now button. No new stadium/Petra photograph was invented; photographic fidelity awaits the promised clean assets.
- Jersey presentation: created image-tool alpha mattes, then applied alpha-only SVG cleanup/mapping to the **original unmodified PNGs**. Generated RGB is not displayed. Collar, fabric, crest, branding and colors still come from the originals. Source hashes match. This replaces the coarse polygon technique, but exact matte edges, halos and overlap still require actual browser visual review.
- Category cards: consistent dark media panels, dimensions, border treatment and contained jersey image. Sportswear, Footwear and Accessories use the existing UI iconography as honest temporary placeholders because their standalone photography is missing; no new product photographs were invented or cropped from the combined mockup. Direction-aware arrows point right in LTR and left in RTL.
- Journey: 2026, 2027, 2030 and Forever remain separate collections. Removed reference-image crops containing embedded lettering/buttons. Current backgrounds are restrained CSS color surfaces pending clean original artwork. All card copy, year labels and the single arrow per card are HTML; Forever has a localized text label. Typography, contrast and spacing were revised.
- Featured products: existing native selection, product functionality and empty state retained.
- Footer: aligned columns/newsletter area and improved responsive spacing. Fixed the Sitemap resource by using native `Sitemap` and importing Arabic/English values (plus a compatibility alias for the old key). Existing functional menu links remain.

## Incomplete asset-dependent requirements

| Requirement | Status |
|---|---|
| Approved Arabic logo | Supplied PNG alpha region is now used directly in header, hero and footer; no new logo generated. The source is an artwork sheet, so consumption uses a bounded CSS viewport rather than exporting/repainting a separate logo PNG. Browser edge/contrast review remains pending. |
| Stadium and Petra | RESOLVED for integration — the new asset sheet supplies a text-free panoramic scene. It is used with its native aspect ratio; CSS fills the sky above. Actual visual composition remains unverified. |
| Clean Journey artwork | RESOLVED for integration — all four text-free regions of the new supplied sheet are connected to the corresponding collections. Headings, years and arrows remain HTML. |
| Standalone Sportswear/Footwear/Accessories photography | BLOCKED — icon placeholders preserve consistent cards without clipped/mockup product photos. |
| Actual current-page screenshot comparison | BLOCKED — attached file duplicates the approved reference; new current-page file not received. |
| Actual desktop/mobile screenshots and visual acceptance | BLOCKED — browser tool reports local browser access unavailable for this chat. |

No logo design, official jersey design, fake product, rating, stock record or extra category was introduced. No additional artwork was cropped from the combined mockup in this phase.

## Verification

- Debug build: PASS, zero errors and zero warnings in this incremental run.
- Release build: PASS, zero errors and zero warnings in this incremental run.
- Existing CS0108 generated VAT reference warning: source remains unchanged; not emitted by these incremental builds.
- Existing functional suite repeated: storefront, Arabic/English native direction attributes, current theme, navigation/category counts, collection counts, search links, JOD, cart/wishlist, empty-cart checkout behavior, customer login/registration/validation, existing administrator authentication and native management pages.
- Added checks: all three alpha-mask assets served, original jersey image SHA-256 equality, no text-bearing hero/journey screenshot crops, and Arabic Sitemap translation.
- Final recorded outcome: **51 passed, 0 failed**. Initial test counted all four jersey images on the page, including the category card. Corrected the selector to the hero container and reran that assertion: exactly three hero images. Initial results are preserved in http-results-initial.json; final results in http-results.json. This was a test-scope correction, not a storefront defect.
- Administration preservation: zero administration source-file hash changes; custom theme CSS does not enter Admin. Original credentials were reused without reset. Full regression of every administrative save/delete operation was not performed.
- Database preservation: table/column fingerprint unchanged. No migrations/schema changes or database recreation. Only the native language-resource import and ordinary test registration/session records were written.
- Visual Studio: actual solution C:\Projects\NASHMI\Source\src\NopCommerce.sln, startup project Nop.Web; Ctrl+F5 starts the workspace Debug executable on 59580 only. Launch profile configuration is semantically unchanged.
- Browser console, rendered no-overflow, actual desktop/tablet/mobile spacing, keyboard interactions and matte compositing: **UNEXECUTED**. CSS/HTML/HTTP assertions do not establish visual correctness. No application screenshots fabricated.

Build logs, hashes, schema comparison and results are in Verification/Phase2A2/. A local test customer was created by the repeated registration test; its generated credentials stay in the excluded verification folder and are not included here.

## Files and architecture

Modified only five existing theme files:

- Views/Home/Index.cshtml
- Views/Shared/Head.cshtml
- Views/Shared/_NashmiCategoryItems.cshtml
- Views/Shared/_NashmiCollections.cshtml
- Views/Shared/Components/FooterMenu/_FooterItem.cshtml

Created ten theme files:

- Content/css/refinement.css, jersey-masks.css
- Content/images/masks/jersey-red-alpha.png, jersey-white-alpha.png, jersey-black-alpha.png
- Content/images/masks/jersey-red-mask.svg, jersey-white-mask.svg, jersey-black-mask.svg
- Localization/en-refinement.xml, ar-refinement.xml

Exact manifest: Verification/Phase2A2/theme-changes.json. Image-tool mode, exact prompt set and project asset locations: Verification/Phase2A2/image-prompts.md. Built-in imagegen was used for masks only; no CLI fallback/dependencies. Alpha masks were visually inspected as intermediate assets. SVG cleanup/measurement code is preserved under Verification/Phase2A2; final page appearance remains unverified. Current masks have a relatively large development payload and need production asset optimization/review before any public release.

No original nopCommerce administration/core/authentication source or original themes were edited. No changes to ORBIT, SmartEvent, the original Downloads checkout, deployment, payments or shipping integrations. No project copy, commit, merge or push.

## Run and rollback

Open C:\Projects\NASHMI\Source\src\NopCommerce.sln in Visual Studio. Use Debug | Any CPU, startup project/profile Nop.Web, then F5 or Ctrl+F5. The final build restored Debug binaries after Release validation.

For rollback, stop Nop.Web, preserve the current theme, then restore the previous NASHMI theme from Verification/Phase2A2/theme-before. Account for newly created files using theme-changes.json so their overrides do not remain active. The only database configuration changes are native Sitemap/Forever resources; these can remain safely unused or be restored through native language administration. No database reset or credential change is needed.

Stop after these refinement updates. The supplied-artwork continuation below resolves the former logo/background integration gaps. Phase 2B still requires explicit approval.


## Supplied-artwork continuation — 2026-12-18

### What arrived

The new 1774 x 887 PNG is an artwork sheet, not a screenshot of the running application. It contains an Arabic logo with real transparent pixels, three jersey reference views, a text-free stadium/Petra/flag panorama, and four clean journey scenes. The entire source is preserved byte-for-byte as Brand/References/approved-artwork-sheet.png and as Content/images/approved-artwork-sheet.png in the theme. SHA-256 copies match. Transparency analysis is saved under Verification/Phase2A2/asset-sheet-update/transparency-analysis.json.

No logo/background regeneration was performed in this continuation. No new artwork was cropped from the old combined homepage mockup. CSS viewports address the separate intended asset regions of the newly supplied sheet, retaining the original source pixels and alpha. There is no newly rasterized standalone transparent-logo file; the site consumes the supplied PNG's transparent logo region directly. The original source edge details, including its top crown boundary, were not repainted or reconstructed.

### Integrated changes

- Replaced old homepage-mockup logo crops with the newly supplied transparent logo region in the header, hero and footer. Same Arabic identity in English and Arabic layouts.
- Added the text-free panoramic stadium/Petra/flag artwork behind the original jersey group. The panorama retains its native aspect ratio with CSS sky above; mobile adapts its viewport. The existing precise seven-pointed white-star SVG flag remains available and visible on narrow layouts where the photographic flag is cropped.
- Connected journey scenes: gold supporters to 2026, red stadium/supporters to 2027, green sunrise/mountains to 2030, Petra/heritage to Forever. No embedded copy/buttons; each live card retains one HTML arrow.
- Retained the three earlier supplied jersey originals and alpha masks. Did not switch to the different jersey illustrations in the artwork sheet's top row. Their source-file hashes still match.
- Retained exactly four product-category slots, native featured-product selection/empty state, native account/cart/search and admin functionality.
- Category photographs for Sportswear, Footwear and Accessories are still absent; their temporary existing icons remain. No product or review records were created.

### Latest verification

- Release build: PASS, 0 errors, 0 warnings in this incremental run.
- Debug build: PASS, 0 errors, 0 warnings in this incremental run. Final launch uses Debug binaries. Existing CS0108 source was not changed.
- 22 focused checks: PASS, 0 failures. Includes both native language directions, three logo placements, removal of old logo crops, supplied background markup, four journey scenes, four categories, original jersey source equality, empty catalog, source PNG serving/hash, search/cart/wishlist/login/register pages, existing administrator sign-in/CSS isolation and product/category admin pages. These supplement the preceding 51 checks; a second account-registration transaction was not repeated for an artwork-only change.
- Actual Visual Studio solution/startup checked; Ctrl+F5 launched C:/Projects/NASHMI/Source/src/Presentation/Nop.Web/bin/Debug/net10.0/Nop.Web.exe on 59580 only. Launch settings remain semantically unchanged.
- Administration source hash comparison: 0 changes. No database configuration/schema mutations in this continuation; original NASHMI_Development setup and administrator credentials retained.
- Retried the existing in-app tab at http://localhost:59580/: tool still reports local browser access unavailable. No actual desktop/mobile screenshots, computed-style checks, console checks or pixel comparison are claimed. CSS positioning and source-alpha presence are not proof of final rendered visual quality.

Results/logs: Verification/Phase2A2/asset-sheet-update/http-results.json, summary.json, debug-build.log and release-build.log.

### Files and rollback

Created theme files: Content/css/supplied-artwork.css and Content/images/approved-artwork-sheet.png.

Modified theme files: Views/Shared/Head.cshtml, Views/Home/Index.cshtml, Views/Shared/Components/Logo/Default.cshtml, Views/Shared/Components/Footer/Default.cshtml, and Views/Shared/_NashmiCollections.cshtml.

Full delta manifest: Verification/Phase2A2/asset-sheet-update/theme-changes.json. The prior theme is preserved under that folder's theme-before directory. To undo just this continuation, stop Nop.Web and restore that backup, accounting for the two newly added files. Then build Debug and start Nop.Web again. No database reset or credential change is necessary.

Still pending: actual browser visual review/screenshots and standalone Sportswear/Footwear/Accessories photography. A vector or standalone high-resolution primary-logo export would help future production packaging, but the supplied transparent region is now integrated. No Phase 2B work has begun.
