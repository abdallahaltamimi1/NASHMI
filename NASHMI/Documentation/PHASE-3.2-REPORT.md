# Phase 3.2 — NASHMI cinematic polish

**Implemented locally. Visual approval is pending.** [Open the storefront](http://localhost:59580/). The browser connection reported “Local browser access is unavailable for this chat” on both attempts. No rendered desktop or mobile checks, screenshots, or hero recording were possible.

## Changes

The storefront changes are confined to `Source/src/Presentation/Nop.Web/Themes/NASHMI`.

- `Views/Shared/_NashmiCollections.cshtml` now renders four independent, lazy-loaded images. The old shared artwork classes could override the chapter backgrounds. The cards no longer use them. The native tag links and localized HTML titles and stories remain in place.
- `Content/images/journey/` holds the four 1672 × 941 WebPs. The original PNGs are in `Brand/References/Phase3.2/`. FFmpeg encoded them at quality 90 without cropping or resizing.
- `Content/css/campaign.css` sets an 87svh desktop minimum with a vh fallback, a stacked mobile composition, feathered player edges, stadium lighting, and a darker backdrop behind the copy. Mousa Al-Tamari remains left, Amer Shafi center and Yazan Al-Naimat right in both languages. The crown-free logo and player files are unchanged.
- Journey uses two wide columns and one column at 760px and below. Each photograph has its own focal position. Larger category panels, square contained product images, a gold-lit jersey banner and larger footer type use the existing storefront content.
- `Content/js/campaign.js` and CSS provide a once-per-tab entrance, subtle pointer movement on fine-pointer desktops, and one-time card reveals. Copy and links remain readable throughout. Reduced motion disables the effects. There is no audio.

| Chapter | Image | Subject |
| --- | --- | --- |
| 2026 | history.webp | Supporters celebrating Jordan’s first World Cup qualification |
| 2027 | glory.webp | Saudi stadium and Asian Cup trophy, an ambition |
| 2030 | future.webp | World Cup trophy and Jordanian flag, a future goal |
| Forever | identity.webp | Petra and Wadi Rum |

## Verification

Commands ran from the project root against the existing development store. The PowerShell scripts below are in `Verification/Phase3.2/`.

| Check | Result |
| --- | --- |
| `snapshot-data.ps1 -Stage before` and `-Stage after` | Matching SHA-256 snapshots for products, prices, stock, attribute combinations, categories and picture metadata/mappings. Both summaries show 60 products, four categories and one existing order. |
| `catalog-regression.ps1` | 242 passed, zero failures. Covered bilingual catalog pages, category controls, search, Journey tags, product selections, stock validation, guest cart and wishlist, customer and admin access. The isolated cart and wishlist were cleared. No checkout or payment. |
| `check-campaign.ps1` | English LTR and Arabic RTL HTML, four distinct served image hashes matching the corresponding files, original player positions, three wordmarks, both calls to action, 16 distinct product cards, compiled CSS and bundled JS syntax passed. |
| `final-read-checks.ps1` | 79 local links and assets returned HTTP 200. Administration source and launch settings matched their baselines. All 34 checked plugin binaries matched existing Debug outputs. |
| `node Verification/Phase3.1/check-cutouts.cjs` | Zero RGB differences for visible pixels between each supplied photograph and its cutout. |
| `node Verification/Phase3.1/check-motion.cjs` and `node Verification/Phase3.2/check-layout-motion.cjs` | Simulated entrance, pointer reset, keyboard focus, touch, repeat visits, blocked storage, reduced motion, live preference changes and one-time reveal passed. Static geometry checks covered 14 widths from 320 to 2560px, including 760/761 and 1000/1001. |

These are HTTP, source, geometry and simulated event checks. Visual review still needs a browser. In a fresh tab for each language, check the entrance, badges, button visibility, Journey crops and scroll motion on desktop and mobile. Repeat with reduced motion enabled. The running application served the new Razor markup and native asset bundles. No full solution build was run. Git status was unavailable because the project root has no Git metadata.

No core, administration, database configuration, runtime, Visual Studio or dependency changes were made. Normal guest and authentication requests used native nopCommerce sessions. No deployment or Phase 4 work was performed.

## Rollback

Restore the three theme files from `Verification/Phase3.2/before/` to their paths listed above. The new Journey images would then be unreferenced. The originals and prior assets remain available. No catalog rollback is necessary.
