# Phase 5C — NASHMI AI shopping assistant

The floating assistant is available in the [main storefront](http://localhost:59580/). It starts in the store language and switches the panel and conversation direction when the shopper changes between English and Arabic. The launcher uses the existing crown-free wordmark, palette and typography. The panel is omitted from checkout and PayPal pages.

- The existing `Nop.Plugin.Widgets.NashmiAI` endpoint now serves the assistant component and supplies native thumbnail URLs and size selection IDs. The theme mounts the component when the existing assistant setting is enabled.
- Catalog filters recognize Jordanian phrases such as «بدي قميص أحمر مقاس اكس اكس لارج تحت ٥٠ دينار». Explicit category, primary color, brand, size, budget, and current unit-discount constraints take priority. Open-ended requests can use the same local Ollama ranker with a four-second storefront deadline. The catalog order remains available if inference times out or returns an invalid ranking.
- Product cards show JOD unit pricing, size availability, and links to the native product pages. Sized items require an explicit selection before the native cart endpoint is called. Voucher checks report current cart eligibility. The shopper applies coupons through the store.

## Verification

| Check | Result |
| --- | --- |
| Build | Debug and Release plugin builds passed with zero warnings or errors. |
| Browser | English desktop and Arabic mobile were visually verified in the storefront. An Arabic prompt switched the English storefront’s panel to RTL. The mobile panel fit within the 390 × 844 viewport and closing returned focus to the launcher. |
| Catalog and cart | The English and Jordanian Arabic XXL searches returned the red Kelme jersey first at 45.000 JOD and all matches stayed below the requested 50 JOD cap. Native cart accepted the selected red XXL variant. The test guest cart was cleared. |
| Brand and discount | An explicit Kelme query returned only Kelme items. With JERSEY15 applied in the test cart, the same jersey appeared at 38.250 JOD with a 6.750 JOD unit discount. The discount-filtered response took 61 ms in that sample. |
| Provider and fallback | The precise English and Arabic prompts took 582 ms and 116 ms, respectively, in one local sample each. A timed-out open-ended Ollama request still returned catalog cards in 4,616 ms. A warm invalid ranking also fell back in 1,679 ms. |
| Preservation | Read-only comparisons matched all 60 products, 315 variants, inventory, orders, and 458 pre-existing customer rows. Native browsing created anonymous guest sessions. Checkout, authentication and payment settings were untouched. |

Product searches use the current catalog’s color and brand descriptions. The chat displays a conversation while the panel is open. Each request is evaluated independently, and its inputs are cleared on page navigation. The local browser test used viewport emulation for mobile.

[English desktop screenshot](/C:/Projects/NASHMI/Verification/Phase5C/assistant-desktop-en.jpg) · [Arabic mobile screenshot](/C:/Projects/NASHMI/Verification/Phase5C/assistant-mobile-ar.jpg)
