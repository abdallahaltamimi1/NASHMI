# Phase 3.1 — NASHMI cinematic storefront

The implementation is running at [localhost:59580](http://localhost:59580/). The [native administration dashboard](http://localhost:59580/Admin) remains protected. **Visual acceptance is incomplete.** The browser tool reported that local browser access was unavailable for this chat. No new browser screenshots, rendered viewport measurements, live animation assessment, console logs or browser performance traces could be collected.

## Storefront

The supplied crown-free Arabic wordmark now appears in the header, hero, footer and static system-error page. The supplied full homepage and player composition are design references only. The hero uses three individually masked photographs above the stadium and Petra landscape. Mousa Al-Tamari appears on the left, Amer Shafi is the larger central figure and Yazan Al-Naimat appears on the right. The group retains that physical order in Arabic and English. On wide screens the copy is on the right as in the homepage reference. On phones the group sits above centered copy.

The new black header retains native language, JOD, search, account, wishlist and cart controls. Red active navigation, dark campaign cards, illustrated journey chapters and the gold promotion follow the mockup. The announcement bar uses the existing brand slogan. The mockup's unverified shipping and 24-hour support claims were omitted. The four approved product categories remain the only main categories. Shop Now jumps to those categories and Explore the Journey jumps to the four native collection links.

The homepage now renders 8 featured, 4 new and 4 Gold Edition items. Previously it showed 20 placements with repeated products. All 16 current product IDs are distinct. The theme reserves one new item per category, then prefers products that have not already appeared. A category's only featured item is retained. Rows can contain fewer items if the catalog changes. All 12 native featured flags, prices, stock, size choices and customer permissions remain managed by nopCommerce. The global stylesheet updates product imagery, wishlist and comparison controls, buttons, typography, forms and shared navigation. The two hero translations are scoped to the theme to avoid changing database resources.

## Files and assets

All paths are relative to the existing project. [The application change manifest](../Verification/Phase3.1/source-changes.json) contains 26 paths and SHA-256 values. Under `Source/src/Presentation/Nop.Web/Themes/NASHMI/` the changes are as follows.

| Change | Files |
| --- | --- |
| Added | `Content/css/campaign.css`, `Content/js/campaign.js`, `Views/Shared/_CampaignHero.cshtml` |
| Added | 13 files in `Content/images/campaign/` listed below |
| Updated | `Views/Home/Index.cshtml`, `Views/Shared/Head.cshtml`, `Views/Shared/_Header.cshtml` |
| Updated | `Views/Shared/_NashmiCategoryItems.cshtml`, `_NashmiCollections.cshtml`, `_NashmiCatalogLinks.cshtml` |
| Updated | `Views/Shared/Components/{Logo,Footer,HomepageProducts}/Default.cshtml` |

The only application change outside the theme is the wordmark and stylesheet in `Source/src/Presentation/Nop.Web/wwwroot/ErrorPage.htm`, served directly by nopCommerce. No administration, authentication, checkout, order or startup source was modified. The decision log and this report are under Documentation. Local backup, QA scripts and results are under `Verification/Phase3.1/`.

All seven original PNG attachments were saved byte-for-byte under [Brand/References/Phase3.1](../Brand/References/Phase3.1/). [Original hashes](../Verification/Phase3.1/source-images.json) match the supplied files.

| Original | Storefront assets and use |
| --- | --- |
| tamari.png, shafi.png, naimat.png | Same stems in lossless WebP with manually traced, antialiased alpha masks. No face synthesis, badge replacement or jersey editing. |
| stadium.png | stadium-960.webp and stadium-1754.webp for responsive loading |
| wordmark.png | Transparent wordmark.webp at 648 × 216, maintaining the approved lettering |
| composition.png, homepage-reference.png | Reference archive only |
| Existing approved artwork sheet | history.webp, glory.webp, future.webp and identity.webp from the four previous clean artwork regions |
| Existing Phase 2B red and black jersey sources | red.webp for Jerseys and black.webp for the Gold Edition panel |
| Theme control | compare.svg for the native compare button |

The standalone [cutout inspection image](../Verification/Phase3.1/cutout-proof.png) shows the masks against a solid background. It is an asset review only. The existing low-resolution catalog issues remain documented in [Phase 3 image quality](PHASE-3-IMAGE-QUALITY.md). Manually traced contours and smaller source photos may show softness on large displays. Before public use, confirm commercial permission for each original photograph, player likeness, badge, kit mark, wordmark and background artwork. The store retains its independent fanwear notice and makes no player endorsement claim.

## Motion and performance

The initial reveal lasts 4.8 seconds. The captain starts at 0.25 seconds, the left player at 1.1 seconds and the right player at 1.65 seconds. Text starts at 2.25 seconds and the shopping links stay visible and actionable throughout. The links settle from 3 to 4.2 seconds. Only the light and haze continue after the reveal. A session flag prevents a repeat entrance. Focus cancels the sequence. Fine-pointer desktops use a maximum 7-pixel lateral movement scheduled by requestAnimationFrame. Reduced motion disables the animation and parallax, including when the preference changes. Without JavaScript the entire composition remains visible. No audio, video or animation library was added.

The three lossless player files total 1,037,510 bytes. Including the shared wordmark and one stadium image, the principal imagery totals about 1.22–1.42 MB before HTTP overhead. The logo is reused. Below-fold product images use native lazy loading. See [local load measurements](../Verification/Phase3.1/image-loads.json). These timings only measure localhost file delivery.

## Verification

| Check | Result |
| --- | --- |
| Solution Release then Debug | Both passed with zero warnings and zero errors after the running host released shared plugin DLLs. The initial file-lock failure is recorded in first-locked-build.log. |
| Final Nop.Web builds after adjusting product selection | Release and Debug passed with isolated output directories and zero errors or warnings. |
| Native [HTTP regressions](../Verification/Phase3.1/http-results.json) | 242 passed, including all 60 bilingual products, four categories, JOD, native search, navigation, account and administrator authentication, cart, wishlist and guest cleanup. The homepage assertion now requires 16 unique IDs. |
| Catalog preservation | Before and after snapshots matched for products, categories, combinations, picture metadata and mappings. No import, migration, order placement, payment, or role change occurred. |
| [Asset and navigation checks](../Verification/Phase3.1/asset-link-results.json) | 75 local targets passed. Administration and launch-setting hashes match. All 34 shared plugin binaries match Debug. |
| Campaign images | All 13 assets served successfully. All WebPs decoded. Every nontransparent pixel in each player cutout matched the RGB of its source. [Pixel results](../Verification/Phase3.1/cutouts.log) |
| [Bilingual campaign](../Verification/Phase3.1/campaign-checks.log) | Correct server-rendered headlines, subtitles, CTA targets, logo slots, physical player mappings, four collections and 16 unique products. Both native bundles passed JavaScript syntax checks. Responsive rules and motion settings were present in compiled CSS. |
| [Motion controller](../Verification/Phase3.1/motion.log) | Passed event-based tests using simulated media queries and storage for entrance, repeat visits, disabled storage, reduced motion, preference changes, pointer reset, touch and focus. |
| Live browser acceptance | Outstanding for Arabic and English at desktop, tablet and mobile sizes. Check the player silhouettes and layering, header wrapping, card control spacing, contrast, keyboard focus, overflow, reduced motion, console and performance when access is restored. |

Build commands used `dotnet build Source\src\NopCommerce.sln -c Release --no-restore` and the equivalent Debug command. Verification scripts in the phase folder include `catalog-regression.ps1`, `snapshot-data.ps1 -Stage after`, `final-read-checks.ps1`, `check-assets.ps1`, `check-campaign.ps1`, `node check-cutouts.cjs` and `node check-motion.cjs`. Run the Node scripts from the project root with the phase folder prefix.

## Screenshots

The previous verified storefront screenshots are preserved as the baseline. The browser connection failed again on retry. The earlier captures do not establish Phase 3.1 visual acceptance.

| Viewport | Before Arabic | Before English | After |
| --- | --- | --- | --- |
| Desktop | [RTL](../Verification/Phase3.1/before/home-desktop-ar.jpg) | [LTR](../Verification/Phase3.1/before/home-desktop-en.jpg) | Unavailable |
| Tablet | [RTL](../Verification/Phase3.1/before/home-tablet-ar.jpg) | [LTR](../Verification/Phase3.1/before/home-tablet-en.jpg) | Unavailable |
| Mobile | [RTL](../Verification/Phase3.1/before/home-mobile-ar.jpg) | [LTR](../Verification/Phase3.1/before/home-mobile-en.jpg) | Unavailable |

## Local runtime and rollback

The default launch selected Microsoft.AspNetCore.App 10.0.16, whose required Microsoft.NETCore.App 10.0.16 was missing. Both 10.0.15 frameworks were installed. The store was started on the same URL using `dotnet exec` with the separate verification-only [runtime configuration](../Verification/Phase3.1/local.runtimeconfig.json) selecting the installed ASP.NET Core 10.0.15 patch. The default F5 path may fail until the installed runtimes match. No system software, launch profile or SQL configuration was changed. To restart this local fallback after stopping it, run [start-local.ps1](../Verification/Phase3.1/start-local.ps1) from PowerShell. Avoid running two hosts on the same port.

1. Stop the NASHMI host and compare current files against NewHash in the change manifest. Review any subsequent changes before replacing files.
2. Restore only files with an OldHash from the corresponding paths in `Verification/Phase3.1/before/NASHMI/`. Restore `before/ErrorPage.htm` to the web project's wwwroot.
3. Move newly added theme files with no OldHash to a local archive outside the theme. Preserve the supplied originals, screenshots and verification evidence.
4. Build Debug and restart the same local store. No database rollback is needed.

Work stops at Phase 3.1. Phase 4, AI integration, live payments and deployment remain outside this change.
