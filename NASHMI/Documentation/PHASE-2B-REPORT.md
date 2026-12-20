# Phase 2B — Complete native catalog

Implemented in the existing `C:\Projects\NASHMI` workspace. Exactly **60 published products**, **four root categories**, **15 products per category**, and **60 registered individual product pictures**. Every record is editable through the original nopCommerce administration dashboard.

## Running the store

- Open `C:\Projects\NASHMI\Source\src\NopCommerce.sln` in Visual Studio.
- Select **Debug | Any CPU**, startup project **Nop.Web**, launch profile **Nop.Web**; press F5 or Ctrl+F5.
- Storefront: [http://localhost:59580/](http://localhost:59580/)
- Administration: [http://localhost:59580/Admin](http://localhost:59580/Admin)
- Existing localhost / NASHMI_Development / Windows Authentication configuration and existing credentials are preserved. No secrets are included in this report.
- Actual Visual Studio DTE inspection confirmed the workspace solution, Nop.Web startup project and Debug configuration; the saved active launch profile is Nop.Web. Ctrl+F5 launched the workspace Debug executable on port 59580. `launchSettings.json` remains byte-identical to its pre-phase snapshot. Browser address-bar/rendering inspection was unavailable.

## Catalog and inventory

The final Phase 2B specification tables govern names and development prices; posters govern visual references. The word “official” embedded in some poster labels was not imported as a licensing claim.

| Main category | Published products | Native size inventory |
|---|---:|---|
| Jerseys / القمصان الرياضية | 15 | S, M, L, XL, XXL; 10 per size |
| Sportswear / الملابس الرياضية | 15 | S, M, L, XL, XXL; 10 per size |
| Footwear / الأحذية الرياضية | 15 | EU 36–46; 10 per size |
| Accessories / الإكسسوارات الرياضية | 15 | One Size development designation; 10 per product |

There are 45 required native Size mappings, 315 attribute values/combinations and 3,300 development units in total. Backorders are disabled; only configured combinations can be purchased. No size is preselected. Accessories have a localized One Size specification, with final fit/dimensions explicitly pending confirmation. This is especially relevant to gloves, guards, headwear and the football. Prices and stock are test data, not verified commercial availability.

Four journey tags each contain 15 products: 2026 We Made History, 2027 Towards Glory, 2030 The Dream Continues, and Forever I Am Nashmi. Gold Edition contains 13 selections; Retro Collection contains four supplied historic jersey references. These are tags/specifications, not additional categories. The 2027/2030 descriptions state future ambitions.

Each product has an English base name and descriptions, Arabic localized name/short/full descriptions and metadata, a design story, one primary category, a journey assignment, colour/size/type/collection specifications, a unique SKU and native SEO slug. English is the native fallback; Arabic values are stored in nopCommerce localization records. There are 120 native related-product mappings (two per product), 12 featured products and eight products marked New. Homepage Featured/New/Gold rows each represent all four categories; New and Gold show one native selection per category. Existing category cards and journey links now resolve to native category/tag pages.

No fabric certifications, materials guarantees, fabricated reviews, verified sales counts or official affiliation claims were added. Supplied original jersey references retain their designs/manufacturer marks/historical crests; the other designs are described as fan concepts. Commercial trademark/crest authorization remains to be confirmed before commercial use.

## Complete product inventory

All prices below are development JOD prices. Full descriptions, stories, collection allocations, colour, sizes, publication flags, source image coordinates and image limitations are in `Database/Phase2B/catalog.json` and `image-map.json`.

| SKU | Arabic name | English name | JOD | Journey |
|---|---|---|---:|---|
| NSH-JER-001 | قميص Kelme الأبيض | Kelme White Jersey | 45.000 | history |
| NSH-JER-002 | قميص Kelme الأسود والذهبي | Kelme Black and Gold Jersey | 50.000 | glory |
| NSH-JER-003 | قميص Kelme الأحمر | Kelme Red Jersey | 45.000 | history |
| NSH-JER-004 | قميص JAKO الأبيض | JAKO White Jersey | 39.000 | identity |
| NSH-JER-005 | قميص Adidas الأبيض | Adidas Retro White Jersey | 39.000 | identity |
| NSH-JER-006 | قميص Adidas الأحمر | Adidas Retro Red Jersey | 39.000 | identity |
| NSH-JER-007 | القميص الكلاسيكي رقم 16 | Classic Jersey No. 16 | 49.000 | history |
| NSH-JER-008 | فخر الأردن | Pride of Jordan | 35.000 | identity |
| NSH-JER-009 | البترا | Petra | 42.000 | identity |
| NSH-JER-010 | الحلم مستمر | The Dream Continues | 35.000 | future |
| NSH-JER-011 | نحو المجد | Towards Glory | 35.000 | glory |
| NSH-JER-012 | روح النشامى | Spirit of Al-Nashama | 35.000 | identity |
| NSH-JER-013 | كتبنا التاريخ | We Made History | 39.000 | history |
| NSH-JER-014 | طريق 2030 | Road to 2030 | 39.000 | future |
| NSH-JER-015 | أنا نشمي | I Am Nashmi | 30.000 | identity |
| NSH-SPW-001 | هودي الإنجاز | Achievement Hoodie | 35.000 | history |
| NSH-SPW-002 | هودي الحلم | Dream Hoodie | 30.000 | future |
| NSH-SPW-003 | هودي أنا نشمي | I Am Nashmi Hoodie | 30.000 | identity |
| NSH-SPW-004 | هودي البترا | Petra Hoodie | 39.000 | identity |
| NSH-SPW-005 | جاكيت المجد | Glory Jacket | 45.000 | glory |
| NSH-SPW-006 | جاكيت النشامى | Al-Nashama Jacket | 39.000 | identity |
| NSH-SPW-007 | جاكيت الأمل | Hope Jacket | 39.000 | future |
| NSH-SPW-008 | طقم الإنجاز | Achievement Tracksuit | 59.000 | history |
| NSH-SPW-009 | طقم المستقبل | Future Tracksuit | 49.000 | future |
| NSH-SPW-010 | طقم الفخر | Pride Tracksuit | 49.000 | identity |
| NSH-SPW-011 | تيشيرت نشمي | Nashmi T-Shirt | 19.000 | identity |
| NSH-SPW-012 | تيشيرت الحلم | Dream T-Shirt | 22.000 | future |
| NSH-SPW-013 | بنطال المجد | Glory Pants | 25.000 | glory |
| NSH-SPW-014 | شورت النشامى | Al-Nashama Shorts | 18.000 | history |
| NSH-SPW-015 | قميص التدريب 2030 | 2030 Training Shirt | 25.000 | future |
| NSH-FTW-001 | نشمي برو | Nashmi Pro | 55.000 | history |
| NSH-FTW-002 | فخر الأردن | Pride of Jordan | 45.000 | glory |
| NSH-FTW-003 | البترا | Petra | 45.000 | identity |
| NSH-FTW-004 | طريق 2030 | Road to 2030 | 59.000 | future |
| NSH-FTW-005 | المجد | The Glory | 49.000 | glory |
| NSH-FTW-006 | الحلم | The Dream | 39.000 | future |
| NSH-FTW-007 | النشامى | Al-Nashama | 55.000 | history |
| NSH-FTW-008 | الأمل | The Hope | 39.000 | future |
| NSH-FTW-009 | الإنجاز | The Achievement | 65.000 | history |
| NSH-FTW-010 | المستقبل | The Future | 45.000 | future |
| NSH-FTW-011 | تدريب برو | Training Pro | 49.000 | history |
| NSH-FTW-012 | جري الأردن | Jordan Run | 45.000 | future |
| NSH-FTW-013 | ملعب النشامى | Al-Nashama Turf | 55.000 | history |
| NSH-FTW-014 | صالات الأردن | Jordan Indoor | 49.000 | identity |
| NSH-FTW-015 | كلاسيك النشامى | Nashmi Classic | 35.000 | glory |
| NSH-ACC-001 | حقيبة رياضية كبيرة | Sports Duffel Bag | 29.000 | history |
| NSH-ACC-002 | حقيبة ظهر نشمي | Nashmi Backpack | 29.000 | glory |
| NSH-ACC-003 | حقيبة أحذية | Shoe Bag | 12.000 | glory |
| NSH-ACC-004 | قبعة نشمي | Nashmi Cap | 12.000 | glory |
| NSH-ACC-005 | قبعة الأردن | Jordan Cap | 12.000 | future |
| NSH-ACC-006 | كوفية الأردن | Jordan Keffiyeh | 15.000 | identity |
| NSH-ACC-007 | وشاح النشامى | Al-Nashama Scarf | 10.000 | future |
| NSH-ACC-008 | قفازات رياضية | Training Gloves | 15.000 | glory |
| NSH-ACC-009 | واقي الساق | Shin Guards | 15.000 | history |
| NSH-ACC-010 | زجاجة ماء | Water Bottle | 12.000 | glory |
| NSH-ACC-011 | منشفة رياضية | Sports Towel | 10.000 | history |
| NSH-ACC-012 | أربطة رياضية | Sports Wristbands | 5.000 | glory |
| NSH-ACC-013 | رباط رأس | Headband | 5.000 | glory |
| NSH-ACC-014 | كرة القدم نشمي | Nashmi Football | 25.000 | future |
| NSH-ACC-015 | دفتر تدريبات | Training Notebook | 8.000 | glory |

## Image mapping and replacement needs

Source attachments are archived byte-for-byte under `Brand/References/Phase2B/`. Exactly 60 local 800×800 WebP derivatives are under `Database/Phase2B/images/`, totaling approximately 1.48 MB before native thumbnail generation. Files are named by SKU, registered through `IPictureService` and linked through native product-picture mappings. Native media storage/thumbnails serve the storefront; views do not point at import staging files or external image hosts.

The original AVIF references include duplicate JAKO/white Adidas files; these were preserved in the archive without creating duplicate products. Original images were contained/padded and converted without redesigning or recolouring them. Historic photograph backgrounds and any existing watermark remain source limitations. Supplied transparent Kelme images retain their supplied edge quality. No back/side photographs were invented.

The other 53 images are user-authorized temporary rectangular extracts from the approved posters. Extraction excludes poster numbering, labels, outer gold frames and promotional headers. It does not generate missing garment portions. Concept prints/brand lettering on the products remain part of the approved designs.

Footwear/Accessories source regions are only approximately 123–133 × 51–55 pixels. Jersey/Sportswear concepts are approximately 268–283 × 164–172 pixels. Upscaling to an 800-square delivery canvas does not add detail. Composite layouts cut off parts of several garments/accessories; final refinement needs high-resolution, complete individual front images for all 53 concepts and higher-quality originals where available. A single image currently uses native gallery zoom; additional gallery views are deferred until actual approved assets exist. All 60 products would benefit from final photography/colour/fit review. Background differences between original photographs and dark poster extracts are retained rather than fabricating photography.

| SKU | Archived source | Crop rectangle (left, top, right, bottom) | Staged derivative |
|---|---|---|---|
| NSH-JER-001 | kelme-white.png | Full supplied original | images/NSH-JER-001.webp |
| NSH-JER-002 | kelme-black.png | Full supplied original | images/NSH-JER-002.webp |
| NSH-JER-003 | kelme-red.png | Full supplied original | images/NSH-JER-003.webp |
| NSH-JER-004 | المنتخب3.avif | Full supplied original | images/NSH-JER-004.webp |
| NSH-JER-005 | المنتخب4.avif | Full supplied original | images/NSH-JER-005.webp |
| NSH-JER-006 | المنتخب1.avif | Full supplied original | images/NSH-JER-006.webp |
| NSH-JER-007 | المنتخب5.avif | Full supplied original | images/NSH-JER-007.webp |
| NSH-JER-008 | jerseys-poster.png | 638, 402, 912, 574 | images/NSH-JER-008.webp |
| NSH-JER-009 | jerseys-poster.png | 940, 402, 1208, 574 | images/NSH-JER-009.webp |
| NSH-JER-010 | jerseys-poster.png | 1238, 402, 1508, 574 | images/NSH-JER-010.webp |
| NSH-JER-011 | jerseys-poster.png | 25, 652, 308, 816 | images/NSH-JER-011.webp |
| NSH-JER-012 | jerseys-poster.png | 342, 652, 610, 816 | images/NSH-JER-012.webp |
| NSH-JER-013 | jerseys-poster.png | 638, 652, 912, 816 | images/NSH-JER-013.webp |
| NSH-JER-014 | jerseys-poster.png | 940, 652, 1208, 816 | images/NSH-JER-014.webp |
| NSH-JER-015 | jerseys-poster.png | 1238, 652, 1508, 816 | images/NSH-JER-015.webp |
| NSH-SPW-001 | sportswear-poster.png | 25, 154, 308, 322 | images/NSH-SPW-001.webp |
| NSH-SPW-002 | sportswear-poster.png | 342, 154, 610, 322 | images/NSH-SPW-002.webp |
| NSH-SPW-003 | sportswear-poster.png | 638, 154, 912, 322 | images/NSH-SPW-003.webp |
| NSH-SPW-004 | sportswear-poster.png | 940, 154, 1208, 322 | images/NSH-SPW-004.webp |
| NSH-SPW-005 | sportswear-poster.png | 1238, 154, 1508, 322 | images/NSH-SPW-005.webp |
| NSH-SPW-006 | sportswear-poster.png | 25, 402, 308, 574 | images/NSH-SPW-006.webp |
| NSH-SPW-007 | sportswear-poster.png | 342, 402, 610, 574 | images/NSH-SPW-007.webp |
| NSH-SPW-008 | sportswear-poster.png | 638, 402, 912, 574 | images/NSH-SPW-008.webp |
| NSH-SPW-009 | sportswear-poster.png | 940, 402, 1208, 574 | images/NSH-SPW-009.webp |
| NSH-SPW-010 | sportswear-poster.png | 1238, 402, 1508, 574 | images/NSH-SPW-010.webp |
| NSH-SPW-011 | sportswear-poster.png | 25, 652, 308, 816 | images/NSH-SPW-011.webp |
| NSH-SPW-012 | sportswear-poster.png | 342, 652, 610, 816 | images/NSH-SPW-012.webp |
| NSH-SPW-013 | sportswear-poster.png | 638, 652, 912, 816 | images/NSH-SPW-013.webp |
| NSH-SPW-014 | sportswear-poster.png | 940, 652, 1208, 816 | images/NSH-SPW-014.webp |
| NSH-SPW-015 | sportswear-poster.png | 1238, 652, 1508, 816 | images/NSH-SPW-015.webp |
| NSH-FTW-001 | complete-catalog.png | 31, 571, 164, 626 | images/NSH-FTW-001.webp |
| NSH-FTW-002 | complete-catalog.png | 181, 571, 306, 626 | images/NSH-FTW-002.webp |
| NSH-FTW-003 | complete-catalog.png | 325, 571, 449, 626 | images/NSH-FTW-003.webp |
| NSH-FTW-004 | complete-catalog.png | 470, 571, 596, 626 | images/NSH-FTW-004.webp |
| NSH-FTW-005 | complete-catalog.png | 615, 571, 740, 626 | images/NSH-FTW-005.webp |
| NSH-FTW-006 | complete-catalog.png | 31, 683, 164, 736 | images/NSH-FTW-006.webp |
| NSH-FTW-007 | complete-catalog.png | 181, 683, 306, 736 | images/NSH-FTW-007.webp |
| NSH-FTW-008 | complete-catalog.png | 325, 683, 449, 736 | images/NSH-FTW-008.webp |
| NSH-FTW-009 | complete-catalog.png | 470, 683, 596, 736 | images/NSH-FTW-009.webp |
| NSH-FTW-010 | complete-catalog.png | 615, 683, 740, 736 | images/NSH-FTW-010.webp |
| NSH-FTW-011 | complete-catalog.png | 31, 794, 164, 845 | images/NSH-FTW-011.webp |
| NSH-FTW-012 | complete-catalog.png | 181, 794, 306, 845 | images/NSH-FTW-012.webp |
| NSH-FTW-013 | complete-catalog.png | 325, 794, 449, 845 | images/NSH-FTW-013.webp |
| NSH-FTW-014 | complete-catalog.png | 470, 794, 596, 845 | images/NSH-FTW-014.webp |
| NSH-FTW-015 | complete-catalog.png | 615, 794, 740, 845 | images/NSH-FTW-015.webp |
| NSH-ACC-001 | complete-catalog.png | 799, 571, 928, 626 | images/NSH-ACC-001.webp |
| NSH-ACC-002 | complete-catalog.png | 948, 571, 1072, 626 | images/NSH-ACC-002.webp |
| NSH-ACC-003 | complete-catalog.png | 1094, 571, 1217, 626 | images/NSH-ACC-003.webp |
| NSH-ACC-004 | complete-catalog.png | 1238, 571, 1361, 626 | images/NSH-ACC-004.webp |
| NSH-ACC-005 | complete-catalog.png | 1382, 571, 1505, 626 | images/NSH-ACC-005.webp |
| NSH-ACC-006 | complete-catalog.png | 799, 683, 928, 736 | images/NSH-ACC-006.webp |
| NSH-ACC-007 | complete-catalog.png | 948, 683, 1072, 736 | images/NSH-ACC-007.webp |
| NSH-ACC-008 | complete-catalog.png | 1094, 683, 1217, 736 | images/NSH-ACC-008.webp |
| NSH-ACC-009 | complete-catalog.png | 1238, 683, 1361, 736 | images/NSH-ACC-009.webp |
| NSH-ACC-010 | complete-catalog.png | 1382, 683, 1505, 736 | images/NSH-ACC-010.webp |
| NSH-ACC-011 | complete-catalog.png | 799, 794, 928, 845 | images/NSH-ACC-011.webp |
| NSH-ACC-012 | complete-catalog.png | 948, 794, 1072, 845 | images/NSH-ACC-012.webp |
| NSH-ACC-013 | complete-catalog.png | 1094, 794, 1217, 845 | images/NSH-ACC-013.webp |
| NSH-ACC-014 | complete-catalog.png | 1238, 794, 1361, 845 | images/NSH-ACC-014.webp |
| NSH-ACC-015 | complete-catalog.png | 1382, 794, 1505, 845 | images/NSH-ACC-015.webp |

## Verification results

- **307 native service checks passed**, including all 60 approved prices, publication, Arabic names/full descriptions, picture mappings, sizes, stock and related products, plus category counts and unique SKUs. Repeated after HTTP cart/wishlist checks; development stock remained unchanged.
- **244 HTTP/application checks passed** across English LTR and Arabic RTL pages. All 60 bilingual detail pages and all 60 native image URLs returned successfully, with correct JOD structured prices.
- Native category listings show 12 items on page one and three on page two. Actual AJAX sorting, page-size changes, price filtering and size/colour/combined specification filters passed. Native SKU and Arabic search, related products, recently viewed products, New, Gold and all four journey links passed.
- Actual cart and wishlist posts passed for sample clothing/footwear/accessory records. Missing required size and quantity 11 against stock 10 were rejected. Selected combinations reported 10 available units. The isolated guest test basket/wishlist were cleaned through native forms; no existing customer basket was altered. No order/payment was submitted.
- Existing administrator and existing local customer authenticated. The original ProductList JSON exposed all 60 SKUs; native editors for each main category exposed price/SKU/inventory controls. Category, attribute, specification, discount, order and customer administration routes returned successfully. Administration source hashes match the pre-phase snapshot.
- Import rerun passed with identical counts for products, categories, attributes/values/combinations, pictures/mappings, tags/specifications and related products. Completed SKUs are skipped so subsequent product price/description/inventory edits are not reset by an ordinary rerun.
- Debug and Release **solution** builds passed with zero errors and zero warnings in these incremental runs. Existing CS0108 in `Nop.Services/Connected Services/EuropaCheckVatService/Reference.cs:328` remains unchanged; this phase did not edit it. Debug outputs were restored after Release because nopCommerce shares plugin output directories between configurations.
- Browser automation reported **“Local browser access is unavailable for this chat.”** Desktop/mobile screenshots, responsive visual acceptance, gallery interaction and JavaScript click-through rendering could not be verified. HTTP tests exercise native endpoints but do not replace visual/browser tests.

Evidence: `Verification/Phase2B/service-checks.json`, `http-results.json`, `filter-verification.log`, `seed-counts.json`, `idempotency-before.json`, `idempotency.log`, `post-http-service-verification.log`, `debug-build.log`, `release-build.log`, `final-debug-build.log`, `visual-studio.json`, and `running-listener.json`.

The initial verification harness posted an indexed Specs field instead of the comma-separated payload used by nopCommerce JavaScript. The harness was corrected; focused native colour/size/combined-filter requests passed. The initial failed log is retained, and final results are in `http-results.json` and `filter-verification.log`.

## Database safety and local tooling

Before catalog writes, read-only queries confirmed **NASHMI_Development**, zero products, zero categories and zero orders. A SQL Server **COPY_ONLY, CHECKSUM** backup was created at `Database/Phase2B/before-catalog.bak`; `RESTORE VERIFYONLY ... WITH CHECKSUM` succeeded. No database restore, reset, creation, installation or schema migration was requested by the importer.

The one-off `Database/Phase2B/CatalogTool.csproj` references the existing Nop.Web/services and adds no package dependencies, web endpoints or runtime startup hooks. It guards the exact localhost database and Windows authentication before writes. Catalog mutations use existing nopCommerce services. Direct SQL is limited to backup verification and read-only counts/rollback order-reference checks. It does not start a listener, request pipeline or scheduled-task startup event. Native records/settings and picture files are the resulting application data, fully manageable in Admin.

Created database data: 60 products, four root categories, 60 category mappings, one Size attribute, 45 required mappings, 315 values/combinations, 60 pictures and picture mappings, six tags with 77 product-tag mappings, four specification attributes with 47 options and 510 product-specification mappings, 120 related-product mappings, localized properties and SEO URLs. Native NASHMI category/journey/Gold settings were bound to their IDs and native sorting/filter/New/recently-viewed switches enabled. Existing users, credentials, roles, orders and permissions were preserved. No customer/order/catalog templates in the administration area were changed.

To verify or intentionally rerun, stop the local NASHMI application, then use the following commands from `C:\Projects\NASHMI` (the tool stays outside the Visual Studio solution/startup):

```powershell
dotnet run --project Database\Phase2B\CatalogTool.csproj -c Debug -- verify
dotnet run --project Database\Phase2B\CatalogTool.csproj -c Debug -- seed
```

The development ownership ledger is `Database/Phase2B/created-records.json`. Keep it with this database; do not reuse its numeric IDs against another database. Backup/tool bin/obj/ledger are excluded from source control. No commit, push or deployment was performed.

## Scoped rollback (provided, not executed)

Stop only the NASHMI local application and run:

```powershell
dotnet run --project Database\Phase2B\CatalogTool.csproj -c Debug -- rollback
```

The tool checks exact target DB and SKU/ID ownership, refuses rollback if the imported products are referenced by orders, soft-deletes only its 60 products and its four categories when no unrelated mappings are present, and restores the previous native setting values. Native soft-deleted rows, localized metadata, pictures, tags, attribute/specification definitions and mappings are retained for audit/recovery; this is a scoped storefront rollback, not a physical purge or exact byte-for-byte database restore. No unrelated products/categories are deleted. The ledger is marked rolled back to prevent accidental reseeding over the audit records. This destructive branch was reviewed but intentionally not executed against the completed catalog.

Theme changes can be reversed independently: restore Home/Index.cshtml and refinement.css from `Verification/Phase2B/home-before.cshtml` and `refinement-before.css`, remove the new `_NashmiCatalogLinks.cshtml`, and reverse only the native-picture branch/injection in `_NashmiCategoryItems.cshtml`. Keep the database backup private; full restore is a separate explicit recovery decision and is not part of the rollback command. After switching build configurations or performing rollback, build the solution in Debug and launch the existing Nop.Web profile.

## Created and modified files

Created:

- `Database/Phase2B/CatalogTool.csproj`, `Program.cs`: guarded native service importer, verifier and scoped rollback.
- `Database/Phase2B/prepare_catalog.py`, `catalog.json`, `image-map.json`, `images/NSH-*.webp` (60): approved manifest and repeatable deterministic image extraction.
- `Database/Phase2B/created-records.json`, `before-catalog.bak`: private local ownership state and backup.
- `Brand/References/Phase2B/`: exact supplied posters, PNGs and six AVIF reference files.
- `Source/src/Presentation/Nop.Web/Themes/NASHMI/Views/Shared/_NashmiCatalogLinks.cshtml`: native New/Gold selections and links.
- `Verification/Phase2B/`: scripts, pre-phase snapshots, endpoint results, image contact sheets and build logs. The contact sheet is an extraction preview, not a browser screenshot.
- This report.

Modified:

- Theme `Views/Home/Index.cshtml`: includes the native catalog selection partial.
- Theme `Views/Shared/_NashmiCategoryItems.cshtml`: consumes native category pictures/URLs.
- Theme `Content/css/refinement.css`: small category-picture and catalog-link layout rules.
- `.gitignore`: protects local backup, ledger and tool build outputs.
- `Documentation/DECISION-LOG.md`: Phase 2B approval, data/asset provenance and deferred visual verification.

No nopCommerce core/admin/authentication source or Visual Studio startup configuration was changed. ORBIT, SmartEvent and the original Downloads nopCommerce source were untouched. No new project copy, production deployment, payment/shipping integration or AI implementation was introduced.

## Remaining limits and phase boundary

Replace temporary low-resolution/cropped artwork and confirm commercial fit, materials, image/mark rights, prices and real stock before sales. Colour and size specification filters describe configured catalog options; they are not a custom live stock-availability filter. Native cart validation enforces actual configured stock. Completed purchases, payment capture, shipping integration and transactional stock deduction were not exercised. Browser visual/mobile acceptance and actual gallery clicking remain blocked by browser access.

Phase 2B implementation is complete for local development. **Phase 3 has not started and requires approval.**
