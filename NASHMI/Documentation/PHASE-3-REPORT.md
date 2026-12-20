# Phase 3 — NASHMI national identity storefront

Phase 3 implementation is complete in the existing `C:\Projects\NASHMI` workspace. Phase 3E has extensive passing evidence, with the final About-page recapture and final console export incomplete because browser access became unavailable after the continuation turn. No new project copy, installation, schema migration, dependency, live payment integration, AI feature, deployment or commit was introduced.

## Running locally

- Storefront: <http://localhost:59580/>
- Administration: <http://localhost:59580/Admin>
- Open `C:\Projects\NASHMI\Source\src\NopCommerce.sln`; select **Nop.Web**, **Debug / Any CPU**, then F5 or Ctrl+F5.
- nopCommerce 5.00.2, .NET 10; existing `localhost / NASHMI_Development / Windows Authentication` retained. Visual Studio's actual startup project and launch configuration were inspected and preserved.

## Implementation

The existing NASHMI theme now supplies shared national-identity tokens, reusable storefront components and native-page styling. Black/white surfaces, Jordanian green actions, red triangular heading marks with a seven-point white star, and restrained gold accents extend the approved homepage composition throughout the store. The approved logo, jerseys and supplied stadium/Petra/Journey artwork remain unchanged.

Catalog, pricing, variants, stock, reviews and permissions still come from native models/services. Empty reviews no longer display an unearned star strip. Layout improvements include mirrored headers, consistent product cards, filters, purchase panels, tables with accessible horizontal scroll regions, checkout steps, account panels, responsive disclosures, focus states, password-eye keyboard controls, notifications and reduced-motion support.

Native content administration was used for 357 Arabic storefront resources, nine English storefront resources, a bilingual missing-page message, Arabic size guidance, AboutUs/ContactUs/LoginRegistrationInfo topics, and the existing offline payment method's development-only instructions. Payment fees, eligibility and active methods were preserved. The About page explicitly identifies 2027/2030 as future ambitions. No `Admin.*` resources or administration source were edited.

## Page inventory

| Area | Completed coverage |
| --- | --- |
| Shared shell | Header, search, account/cart/wishlist controls, navigation, footer, focus and responsive states |
| Discovery | Home, four categories, product grids/lists, sorting, pagination, price/specification filters, search, tag and recent-product listings |
| Product | Native gallery, price, required sizes, purchase actions, stories, specifications, related items and real-review states |
| Shopping | Empty/filled cart, wishlist and comparison; coupon/gift-card controls; notifications |
| Checkout | Billing/shipping address, shipping method, offline payment, payment instructions, review, confirmation |
| Identity | Login, registration, password recovery and validation states |
| Customer | Profile, address list/edit, order history and order details; native account navigation retained |
| Content/status | About, contact, native topic surfaces, 404, static bilingual system-error fallback, empty and loading states |

Shared styles also cover native optional account/content screens; their business features and content were not expanded. Screenshots focus on the major approved flows rather than every optional nopCommerce route.

## Changed files

Paths below are relative to `Source/src/Presentation/Nop.Web/Themes/NASHMI/` unless stated otherwise.

| Change | Files |
| --- | --- |
| Added shared identity/styles | `Content/css/tokens.css`, `Content/css/storefront.css`, `Content/images/identity-mark.svg` |
| Added progressive accessibility | `Content/js/storefront.js` |
| Added native view overrides | `Views/Common/PageNotFound.cshtml`, `Views/Product/_ProductReviewOverview.cshtml` |
| Updated shared views | `Views/Shared/Head.cshtml`, `_Root.cshtml`, `_ProductBox.cshtml` |
| Updated native footer components | `Views/Shared/Components/Footer/Default.cshtml`, `FooterMenu/Default.cshtml`, `FooterMenu/_FooterItem.cshtml` |
| Added importable resources | `Localization/ar-phase3.xml`, `en-phase3.xml`, `ar-error.xml`, `en-error.xml` |
| Updated static fallback | `Source/src/Presentation/Nop.Web/wwwroot/ErrorPage.htm` |

The static fallback is the only application file changed outside the theme: native ErrorController serves that file directly. No controller, library, authentication or administration implementation was changed. Its original is backed up. The source-change manifest records all 17 paths and SHA-256 values at `Verification/Phase3/source-changes.json`. No theme file was removed.

Added documentation: this report, `PHASE-3-IMAGE-QUALITY.md`, and a Phase 3 decision-log entry. Local test scripts, snapshots, logs and screenshots are isolated under the already ignored `Verification/Phase3/` directory; no credentials are reproduced here.

## Acceptance evidence

Final results are recorded in `Verification/Phase3/`:

- `debug-build.log`, `release-build.log`, `debug-final-build.log`: solution builds. Debug outputs were restored after Release because native plugin output directories are shared.
- `web-final-debug-build.log`, `web-final-release-build.log`: Nop.Web also rebuilt successfully in both configurations after the final CSS adjustment; Debug was restored and the existing Visual Studio profile restarted.
- `http-results.json` / `catalog-regression.log`: **242 checks passed** across native storefront, catalog, authentication and administration.
- `service-verification.log`: **307 native service checks passed**, using the existing catalog verifier in **verify** mode only; no seed or rollback executed.
- `before-catalog.json` / `after-catalog.json`: identical products, categories, variant combinations, picture metadata and product-picture mappings after the test stock was restored.
- `visual-results.json`, `browser-interactions.json`, `browser-console.json`: actual browser viewport, direction, image/overflow and interaction evidence.
- `checkout-result.json`, `mail-guard-result.json`: approved local offline order test and cleanup.
- `asset-link-results.json`, `plugin-output-results.json`: **71 observed local assets/navigation targets passed**; all **34** shared plugin binaries match Debug outputs. Administration source and launch-settings hashes remain unchanged.

Actual browser evidence contains **104 distinct page/viewport/language states**, all with matching document/client width and no broken loaded images, **105 usable screenshot files**, and **nine passing focused keyboard/form/cart interaction checks**. Earlier failed iterations remain in `visual-history.json`; `visual-results.json` retains the last result for each named state. Screenshot dimensions were independently checked. The console file describes earlier observed clean reads and explicitly records that a final raw export was unavailable.

An actual order was placed using the existing offline method and a synthetic development address after explicit terms-checkbox approval. Native confirmation and customer order pages worked. Order **#1 was cancelled through native administration**; size stock moved 10 → 9 → 10. No funds were collected and no shipment was created. Three unsent test notifications were removed while the email job was paused; original queued messages were preserved and the job's original configuration was restored. The cancelled order and synthetic test address remain as audit records. Temporary wishlist/comparison selections were cleared.

Debug and Release completed with zero errors and zero reported warnings in these builds. The previously observed generated-code CS0108 warning at `Nop.Services/Connected Services/EuropaCheckVatService/Reference.cs:328` was not changed; incremental output is not evidence that this historical warning was fixed. The database-dependent upstream installation test suite was not executed because it can create/change databases.

Visual acceptance uses actual browser viewports at 1440 × 1000 (desktop), 768 × 1024 (tablet) and 390 × 844 (mobile), in Arabic RTL and English LTR. This is browser viewport testing, not a claim of physical-device or multiple-browser-engine coverage. Intentional 404 requests are expected; no production failure was deliberately induced to test the static fallback.

## Screenshots

Actual images are indexed in [SCREENSHOTS.md](../Verification/Phase3/SCREENSHOTS.md) and stored in `Verification/Phase3/screenshots/`. Major pages have `*-desktop-en`, `*-desktop-ar`, `*-mobile-en` and `*-mobile-ar` captures. Tablet captures cover home, category, product, account, wishlist and order details. Checkout captures were taken during the approved test; order-detail captures show the cancelled audit order. The About captures precede the final reading-column centering adjustment.

Before/after examples:

| Page | Before | After |
| --- | --- | --- |
| Home | [Before](../Verification/Phase3/before/home-desktop-en.jpg) | [English desktop](../Verification/Phase3/screenshots/home-desktop-en.jpg), [Arabic mobile](../Verification/Phase3/screenshots/home-mobile-ar.jpg) |
| Category | [Before](../Verification/Phase3/before/category-desktop-en.jpg) | [English desktop](../Verification/Phase3/screenshots/category-desktop-en.jpg), [Arabic mobile](../Verification/Phase3/screenshots/category-mobile-ar.jpg) |

The captured viewport can end above lower page sections. Full-page homepage capture was unavailable in the browser, so viewport screenshots were used. IAB screenshot dimensions can differ slightly from requested viewport dimensions because of browser rendering/scrollbars.

## Remaining limits

- See [PHASE-3-IMAGE-QUALITY.md](PHASE-3-IMAGE-QUALITY.md) for the 53 temporary poster-derived product images and required replacements. Upscaling has not created new detail. Approved source designs were preserved.
- Commercial rights to third-party marks/images, final fit/material claims, legal-policy content, commercial stock/prices and delivery promises still require owner review before production. Existing configured shipping names/rates and country data were retained.
- Forms were checked without sending a real contact message, newsletter subscription or password-reset email. Existing passwords and authentication logic were preserved. No real payment, live shipping service or production deployment was tested.
- System fonts are used without adding external font dependencies. A broad accessibility audit and cross-engine/physical-device testing are outside this local acceptance pass.
- Browser access initially worked after permission was allowed and supported the saved acceptance evidence. After the user's final continuation, the browser tool reported local access unavailable. The last About-page centering CSS is confirmed served by the running store, but its visual recapture, a final console export and resetting the temporary browser viewport could not be completed. Full visual sign-off remains incomplete for that final adjustment; earlier successful real-browser checks are not HTTP-only claims.

## Rollback

Rollback is optional and has **not** been executed. Stop the NASHMI application before restoring source; do not restore/recreate the database or remove catalog/customer/order records.

1. Compare each current file with its `AfterSha256` in `Verification/Phase3/source-changes.json`. If a file has changed since this phase, review it rather than overwriting newer work.
2. Restore the six modified theme files from their corresponding paths in `Verification/Phase3/before/NASHMI/`, and restore the original static `ErrorPage.htm` from `Verification/Phase3/before/ErrorPage.htm`. Move the ten added theme files listed in the manifest to a dated rollback archive under `Verification/Phase3/`; do not delete unrelated files or replace the whole project.
3. In native Administration → Languages, import the scoped `before/ar-phase3-rollback.xml` and `before/en-phase3-rollback.xml` for their corresponding languages. The two added missing-page-description resources may remain unused after the override is removed; deleting unrelated language resources is unnecessary.
4. Restore only the three topic forms from `before/topic-AboutUs.json`, `topic-ContactUs.json`, `topic-LoginRegistrationInfo.json`; restore Arabic Size guidance from `before/attribute-values.json` and offline instructions from `before/offline-payment-copy.json` through their existing native editors. Preserve all current security/store mappings. In scripted form restoration, normalize single-element JSON arrays such as `TopicTemplateId` to their scalar value and obtain a fresh antiforgery token.
5. Rebuild Debug and restart the existing Nop.Web profile. Retain cancelled test order #1 and its synthetic address as audit history. The email job is already restored and needs no rollback.

Phase 4 remains unstarted.
