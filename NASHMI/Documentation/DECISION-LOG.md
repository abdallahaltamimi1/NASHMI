# Decision Log

## Approved by the master specification

- Platform: nopCommerce 5.00.2, .NET 10, ASP.NET Core/C#, SQL Server.
- Independent root: `C:\Projects\NASHMI`; original download remains untouched; copied source lives in `Source/`.
- Single-store Jordanian merchandise business; exactly four collections and at least 15 distinct physical products each.
- Arabic and English with RTL/LTR; JOD currency.
- Two business-facing roles: native Administrators and Registered. Preserve Guests/system roles; no vendors/sellers/additional business-facing roles.
- Native nopCommerce commerce/admin capabilities preferred; independent `Nashmi` theme and `Nop.Plugin.Widgets.NashmiAI` later.
- Do not implement digital goods, audio, fifth collection, multi-vendor, unapproved core changes, or unapproved payment/deployment.
- Phase 1A workspace, restore, Release build, read-only SQL checks, asset inventory, documentation are authorized. No database creation/migration/install in Phase 1A.
- No commit/push without explicit approval; phases require reports and explicit approval.

## Proposed, not final

- SQL development database name `NASHMI_Development` (confirmed currently absent); Windows Authentication.
- Demo coupon codes and values: NASHMI10 10%, HISTORY2026 15%, ASIA2027 20%, DREAM2030 10%, JORDAN 5 JOD. Values may change; do not configure before the commerce phase.
- Development payment methods should be safe test methods until real integration receives separate approval.
- Theme view override list and AI retrieval design in `ARCHITECTURE.md` are implementation recommendations to confirm against source in their respective phases.

## Unresolved permissions and decisions

- Rights to use nashamafanmark.pdf, jersey/product references, logos, trophy/federation marks, photography, and fonts. Nothing is cleared based on missing attachments.
- AI provider/model, retention policy, privacy notice details, and operational limits.
- Final mockup/design sections and exact typography/assets; approved visual mockup has not been supplied.
- Product concepts, catalog copy, actual inventory/prices, fulfillment/shipping/tax/payment configuration.
- Deployment host/domain, security operations, backups, and public release approvals.

## Technical findings

- nopCommerce source reports version 5.00.2; targets net10.0; local installed SDKs/runtime are compatible.
- SQL localhost connection succeeded read-only to master as Windows user; server `DESKTOP-2SGK0CA`; `NASHMI_Development` does not exist.
- Phase 1A Release build succeeded with one CS0108 generated VAT proxy warning; details in `PHASE-1A-REPORT.md`.

## Phase 2A authorization and implementation

The user explicitly approved storefront theme work in the Phase 2A pasted request. It supersedes the former dark/gold theme direction with white #FFFFFF, black #000000, green #007A3D and red #CE1126; the theme system name is now uppercase NASHMI. An independent theme was created and activated through native nopCommerce settings. Store branding metadata was set through the native Store admin endpoint. Arabic ar-JO (RTL) was added through native Language administration and resources imported through native XML import. No custom schema or admin UI changes.

Phase 2A verification used native HTTP forms and generated one local test customer with an @nashmi.example address; details are excluded from source control under Verification/Phase2A/test-customer.json. The existing administrator credentials were reused without modification. Browser access remained unavailable; visual responsiveness, screenshots, and console checks were not claimed as passed. See PHASE-2A-REPORT.md. Phase 2B remains gated by explicit approval.

## Phase 2A.1 — Approved Arabic identity and store structure

The attached homepage mockup and Phase 2A.1 request supersede the Phase 2A wordmark/direction. The approved brand is Arabic-only نشمي, with red lettering, gold crown/accent and flag-inspired white-star artwork. Palette adds premium gold #D4AF37. The slogan is الحلم لا ينتهي بالتأهل / THE DREAM DOES NOT END WITH QUALIFICATION.

Main product categories are exactly Jerseys, Sportswear, Footwear and Accessories. The future approved catalog is exactly 60 products, 15 per product category, superseding the earlier per-story-collection allocation. 2026/2027/2030/Forever remain separate storytelling collections with native tag bindings. 2027/2030 are ambitions. No catalog records were created in this phase.

The combined approved reference is preserved at Brand/References/approved-homepage.png. Standalone logo/jersey originals are pending a user-provided folder path. Current artwork uses CSS crops of supplied pixels; no substitute approved logo or generated jersey was invented. Transparent logo packaging and visual acceptance remain blocked. Browser screenshots/console/responsive verification were unavailable. See PHASE-2A1-REPORT.md.

JOD was configured through native currency admin as the sole published/base currency in the empty development store; installer USD was unpublished. No live conversion provider was added. Store name is Arabic نشمي. The existing administrator and all administration source remain unchanged. Phase 2B still requires approval.


## Phase 2A.1 continuation — supplied jersey references

The latest user-supplied jersey screenshots replace the temporary mockup jersey crop. PNG files are preserved unchanged; only CSS presentation is applied. The PDF contains secondary fan-mark artwork, so it does not replace the approved crowned primary logo. No Phase 2B catalog work is authorized by receipt of these files.

## Phase 2A.2 clarification and partial visual refinement

The supplied screenshot duplicates the approved reference byte-for-byte. The user's clarification confirms no standalone stadium/Petra/Journey assets and prohibits further artwork cropping from the combined mockup. Existing hero/Journey background crops were removed; CSS surfaces and existing icon placeholders are temporary and explicitly not substitute original photography. All Journey copy/arrows are now HTML. No new logo was invented.

The reply promised a standalone white-background logo and actual page screenshot, but neither file had arrived at execution end. Exact transparent-logo extraction remains blocked. Jersey masking uses generated alpha only over unchanged original PNG RGB. See PHASE-2A2-REPORT.md for passed builds/checks and blocked visual acceptance. Phase 2B remains unapproved.


## 2026-12-18 — Phase 2A.2 supplied-artwork continuation

The user's new PNG supplies the previously missing transparent logo region, stadium/Petra panorama and clean Journey scenes. Preserve its pixels/alpha and consume the intended regions in the existing theme. Retain the earlier three original jersey PNGs; do not replace their designs from the sheet's illustrative jersey row. No new generation, catalog, administration/core, database or startup changes. Integration checks pass; browser visual acceptance remains unverified. Phase 2B remains unapproved.

## 2026-12-18 — Authorized Phase 2B native catalog

The user's explicit Phase 2B specification authorizes exactly 60 native products and development stock/prices: 15 Jerseys, 15 Sportswear, 15 Footwear and 15 Accessories. It supersedes the earlier catalog gate. Final pasted SKU/name/price tables govern catalog data; supplied posters govern concept visuals. The user's complete 60-product poster supplies the bottom-left Footwear and bottom-right Accessories references and explicitly authorizes temporary individual extractions without waiting for higher resolution.

Seven original jersey references were preserved; 53 concept images were extracted deterministically without synthesizing missing garment portions or reverse views. All product data, required sizes, stock, localization, categories/tags, specifications and pictures use native nopCommerce records/services. Four journey collections remain tags (15 products each); Retro and Gold are promotional tags. No official licensing/manufacturing claims were added; mark rights, real fit, commercial stock/prices and final imagery remain to be confirmed. Low-resolution limits and source coordinates are recorded in PHASE-2B-REPORT.md and Database/Phase2B/image-map.json.

The database was checked and backed up before import. The one-off guarded service importer is outside the application startup/solution, with SKU idempotency and scoped soft-delete rollback. Core/admin/authentication/startup source remains unchanged. Actual native service and HTTP verification passed; browser screenshots and desktop/mobile visual acceptance remain unavailable. Phase 3 is still gated by approval.

## 2026-12-18 — Authorized Phase 3 national identity and visual acceptance

The user's Phase 3 specification authorizes all subphases 3A–3E in the existing NASHMI workspace and supersedes the previous Phase 3 gate. The new palette (#000000, #FFFFFF, #007A3D, #CE1126, #C9A55C) governs shared theme tokens. Approved logo/jersey/artwork pixels, the 60-product catalog, JOD, native administration/authentication and Visual Studio startup remain preserved. The native static system-error HTML is the only application file changed outside the theme; its original is retained. No new dependencies or schema changes were introduced.

The user enabled localhost browser permission, making actual Arabic/English desktop, tablet and mobile acceptance possible. Shared responsive/native-page styling, keyboard disclosures, product and account surfaces, bilingual native content and scoped storefront localization were completed. Optional native account functionality remains native. Low-resolution imagery is documented separately in PHASE-3-IMAGE-QUALITY.md.

The user explicitly approved one local offline development checkout including the terms checkbox, followed by cancellation and stock restoration. Test order #1 is cancelled and retained for audit; stock is restored, no funds or shipment were created, unsent test emails were removed and the email task was restored. No password/authentication changes occurred. See PHASE-3-REPORT.md and ignored Verification/Phase3 evidence. Phase 4, AI, live payments and deployment remain unapproved and unstarted.

## Phase 3.1 — Cinematic campaign

The approved Phase 3.1 brief and seven supplied images supersede the crowned logo and earlier homepage hero. Use the separate crown-free Arabic wordmark, three original player cutouts and the stadium. The full mockup and composite remain reference material. Native product and tag data still drive the storefront. The presentation selects 16 distinct products to avoid repeated cards and duplicate wishlist dialogs. No database, administration or launch configuration changes were needed.

The local store uses an isolated 10.0.15 runtime configuration while the default ASP.NET Core 10.0.16 installation is missing the matching base runtime. Real browser checks and new screenshots remain outstanding because the local browser connection was unavailable. Commercial image, likeness and mark permissions remain unresolved. See PHASE-3.1-REPORT.md. Phase 4 remains unstarted.

## Phase 3.2 — Independent Journey artwork and hero polish

Use the four supplied scenes as individual WebPs with localized HTML and existing collection links. Keep the 2027 and 2030 stories aspirational. Preserve the crown-free wordmark and original cutouts. The hero uses an 87svh desktop minimum, a stacked mobile layout and motion that respects user preferences. Commercial rights remain unverified. The local browser connection was unavailable, so visual approval is pending. See PHASE-3.2-REPORT.md. Phase 4 remains unstarted.

## Phase 4 — Native discount campaigns

The Phase 3.2 visual direction is approved. Use native discount records for all five coupons and a requirement plugin for first-order eligibility and cross-type stacking. ROAD2030 uses the 15 existing 2030 products as native SKU assignments. The public Offers page lists active campaigns in English and Arabic. Browser screenshots and end-to-end checkout are pending. See PHASE-4-REPORT.md.

Phase 4 final acceptance passed with one authorized JORDAN5 offline checkout. The order was cancelled and stock and mail settings were restored. Keep the cancelled order and native redemption entry as audit records. Cancelled orders are excluded from eligibility counts. The Phase 4 report records the results and remaining visual checks.

## Phase 4.1 — PayPal Sandbox preparation

Keep the native store currency and order accounting in JOD. Convert only the final payable amount at the PayPal Sandbox boundary. Use process-scoped credentials, a Development-only opt-in and Sandbox webhook validation before showing PayPal. The bundled plugin stays uninstalled and inactive while registration is blocked. See PHASE-4.1-REPORT.md for the mocked results and the remaining Sandbox steps.

## Phase 5B — Local NASHMI AI backend

Use a standalone widget plugin and a replaceable Ollama ranker. Native nopCommerce services supply commerce facts and validate voucher eligibility in the current session. The model ranks candidate IDs within a bounded list. Local CPU requests avoid the current Ollama GPU toolchain failure. The Development store uses Qwen 2.5 0.5B after successful live English and Arabic requests. See PHASE-5B-REPORT.md for verification and limits. Storefront chat implementation remains gated.

## PayPal Sandbox — Merchant application ready

Install the bundled PayPal Commerce plugin in the local Development database and retain Check / Money Order as the active checkout method pending credentials. Keep native order accounting in JOD and convert the payable total to USD at an explicit Sandbox rate. Require provider approval before placing a native order and serialize placement and settlement per order in the local process. Enter app credentials at masked local prompts. PayPal buyer and webhook verification await authenticated Sandbox setup. See PAYPAL-SANDBOX-REPORT.md.

## PayPal Sandbox — Dashboard credential entry

Use the existing PayPal Commerce configuration route in nopCommerce to enter and verify Sandbox app credentials. Restrict the page to direct localhost requests by an administrator with payment configuration permission. Save credentials only after Sandbox OAuth succeeds and encrypt them using a separate Windows user-protected key ring. Checkout stays independently gated by the merchant, rate, verified capture webhook and native plugin activation. See PAYPAL-SANDBOX-REPORT.md.

## Sign-in input fix

Use the existing base font size token on sign-in fields so they remain editable when nested in the legacy zero-sized input wrapper. Browser checks covered English and Arabic entry. Native authentication and PayPal access checks passed. See SIGN-IN-INPUT-FIX.md.

## PayPal Sandbox — Isolated end-to-end verification

Use a separate local database, Windows-protected settings and loopback checkout on port 59581. The temporary public HTTPS relay serves the capture callback route only. The genuine Sandbox application accepted the credentials and callback registration, and the English and Arabic checkout flows produced verified uncaptured USD quotes. Keep notification delivery paused in the isolated store. Buyer approval, capture and signed event replay passed on order 3.

## PayPal Sandbox — Order 3 performance

Cache successful PayPal checkout readiness for 30 seconds, retain live verification for webhook signatures, and use asynchronous wallet requests and localized confirmation progress. Add opt-in stage timings in the isolated plugin. The actual order delay correlated with an admin locale lookup waiting for SQL Server query memory immediately before the stock write. See [the order 3 report](PAYPAL-SANDBOX-ORDER-3-REPORT.md).

## PayPal Sandbox — Main store activation

Enable the verified PayPal Sandbox wallet alongside Check / Money Order in NASHMI_Development. Preserve its encrypted credentials and verified JOD conversion rate. Move the capture subscription to a temporary route-only HTTPS relay for port 59580. Leave the isolated test order in its separate database. See [activation and verification](PAYPAL-SANDBOX-END-TO-END.md#main-store-activation).

The PayPal Sandbox phase is approved and complete. After reboot, restart the local relay and Quick Tunnel and update the same callback in PayPal Sandbox and NASHMI administration. See [the restart runbook](PAYPAL-SANDBOX-END-TO-END.md#restart-the-https-webhook-after-reboot).

## Phase 5C — Storefront shopping assistant

Mount the existing NashmiAI plugin in the Nashmi theme. Parse explicit Jordanian Arabic and English shopping constraints before ranking and reserve Ollama for open-ended requests. Use native images, stock checks and cart requests with explicit size selection. The existing plugin switch controls visibility and query access. See [the Phase 5C report](PHASE-5C-REPORT.md).

## Jordanian storefront redesign

Use the previously approved Phase 3.1 homepage mockup as the visual reference, with the current crown-free logo, player photography and Journey artwork. Share the theme palette and size controls across the storefront and assistant. Keep the native size attribute field as the submitted value and retain the existing PayPal review-before-approval and verified-capture flow.

The Debug solution build passed with zero warnings and errors. Visual Studio F5 opened the Nop.Web profile on port 59580. Browser checks covered the English desktop homepage, cart and sign-in, the Arabic mobile homepage, native XXL selection in both languages, and an Arabic assistant recommendation with its live JOD price and size-gated cart button. The 60 product records, 315 variant records and 4 order records matched their pre-change checksums. The scheduled native guest cleanup ran between database snapshots. No payment was submitted during the redesign checks.

## University assignment coverage

Add a bilingual All Products page with combined name, color, JOD price, stock and discount filters and native pagination. Show targeted public coupon offers with their codes and leave eligibility and totals to the native cart. Existing category, product, discount and registered customer records matched their pre-check digests. See [assignment coverage](ASSIGNMENT-COVERAGE.md).

## Checkout address input fix

Set readable typography and consistent spacing on checkout address fields and place required markers beside their labels. Give each country selector its own state controls and allow state selection when the latest lookup finishes. English and Arabic guest checkout both reached shipping methods. The temporary addresses and cart item were removed. See [checkout address verification](CHECKOUT-ADDRESS-FIX.md).

## Storefront artwork and jersey approval

Use the red PDF wordmark for storefront branding and remove the repeated hero mark. The owner approved replacing four shields on jerseys 008, 009, 012 and 013 with the supplied JFA eagle while leaving 007 unchanged. Keep the originals in nopCommerce and apply the changes in the theme. Permission for public commercial use of third-party marks and player photos remains unverified. See the [verification report](../Verification/Polish/REPORT.md).

## Merchandise and Journey collections

Keep all existing product and collection assignments. Use the supplied tournament patches on the Glory Jacket and Dream T-Shirt as independent fan concepts. Use a colorful Wadi Rum print on the Nashmi T-Shirt. Limit new flag graphics to accessories, alongside the approved red wordmark. Keep the homepage and jersey photos unchanged. Public commercial rights to the tournament artwork remain unverified. See [photos and checks](../Verification/Collections/REPORT.md).

## Night stadium homepage

The nighttime football brief supersedes the dusk proposal. Use the supplied three-player composition over the illuminated stadium. Retain Petra in Forever and place Our Journey before Shop by Category. See the [live browser checks](../Verification/NightStadium/README.md).

## Match kits and player 11

The approved collection corrections extend the earlier two tournament mockups to all relevant apparel. Use the supplied shield on player 11, keep the existing collection assignments and preserve Forever. Center the patches on tops and use the thigh for Glory Pants. These are fan concepts with unverified commercial rights. See the [contact sheets and storefront checks](../Verification/MatchKits/REPORT.md).

## Product cards and homepage carousels

Show each section's full eligible set with jerseys and collection apparel first. Products may appear in multiple rows and share their native wishlist dialog. Use manual side arrows, pagination and four cards at desktop widths. Keep the original images, Journey and collection links. See [bilingual storefront checks](../Verification/ProductCarousels/REPORT.md).

## Homepage cards and Gold Edition

The approved homepage redesign includes Journey, category and product cards. Keep their original images and destinations, reuse the Gold Edition campaign banner, and coordinate the opening four products in each carousel to give distinct jerseys and tournament merchandise priority. Retain each full eligible set and native controls. See the [homepage verification report](../Verification/HomepageCards/REPORT.md).

## Our Journey separation from the hero

Retain the approved cards, imagery, typography and star accents. The light section background, breathing room below the hero and the green backing behind the existing title distinguish Our Journey from the stadium scene. See the [section verification report](../Verification/JourneyTimeline/REPORT.md).

## Our Journey on white

The latest direction replaces the ribbon and woven background with the same heading, green star and white surface as Shop by Category. Keep the hero spacing and use a responsive gap between the unchanged angled cards. See [verification](../Verification/JourneyTimeline/WHITE-BACKGROUND.md).

## Desktop storefront polish

Use compact sports headings, neutral product surfaces and green shopping controls. Preserve the approved hero and cards. Reuse the existing cart translation in the footer. See the [desktop check](../Verification/DesktopPolish/REPORT.md).

## Assistant football player

Use an original number 7 player in a Jordan-inspired red national kit for the fixed assistant launcher. The transparent 3D renders use an original flag shield and seven-pointed star without federation or manufacturer marks. Keep the still pose for reduced motion and open chat directly from the keyboard. See the [player verification](../Verification/FootballPlayer/REPORT.md).

## Black and gold assistant kit

The supplied Jordan jersey and AFC Asian Cup 2027 artwork supersede the red kit. Retain the character and rig, enlarge the launcher by 30% and place the held ball below the central patch. Show a randomized storefront-language greeting once per tab session. See the [updated verification](../Verification/GoldPlayer/REPORT.md).

## Freestyle and goal celebration

Keep the approved player and render new poses offline. Rotate freestyle skills between alternating foot taps. Use a finger spin during assistant searches and a silent 2.78-second shot, jump and Jordanian flag wave after a confirmed assistant cart addition. The same celebration appears occasionally during idle play. The still launcher serves reduced-motion users. See the [freestyle verification](../Verification/Freestyle/REPORT.md).

## Shopping companion

Use the existing catalog artwork and cart line variants to dress the player. Precompute apparel, footwear and accessory layers offline. Keep the shorter idle goal and use a nine-second version for successful cart additions. The paid-order routine uses the original character with new 3D poses based on the requested written sequence. Issue the celebration once from a verified order view under the store's lock with a persistent order attribute. Keep checkout entry and payment processing unchanged. See the [companion verification](../Verification/Companion/REPORT.md).

## Storefront forms, header and About Us

Keep sign-in or sign-out beside the wishlist and cart. Use the footer for account, order and contact links. Reuse the existing bilingual About Us topic with the stadium, Petra and four linked collections. Apply shared form styles and green actions in the theme. See the [focused browser checks](../Verification/StorefrontTouchup/REPORT.md).

## Compact storefront header

Use a compact search disclosure with the existing search form and suggestions. Group customer links in an Account dropdown with hover, touch and keyboard navigation. Keep wishlist and cart shortcuts and show the cart count directly. See [header verification](../Verification/CompactMasthead/REPORT.md).

## Homepage spacing and continuity

Carry the stadium background into Our Journey and use a shared neutral surface for the shopping sections. Align the wide desktop grids with the Gold Edition banner and show five products at 94rem and above. Keep the existing artwork, order and carousel behavior. See [homepage verification](../Verification/HomeFlow/REPORT.md).

## Customer storefront consistency

Use the home sports typography, green actions and neutral backgrounds across shopping and customer pages. Keep the home controller outside the new stylesheet. Use existing tag settings for collection artwork, native catalog routes for empty states and localized form labels. See [storefront review](../Verification/StorefrontPolish/REPORT.md).

## About Us brand story

Show a bilingual supporter story on the public AboutUs topic. Use existing Jordanian imagery, the four configured collection destinations and the mascot's football poses. Keep 2027 and 2030 aspirational, identify NASHMI as independent, and keep the demo separate from shopping and payment state. See [About Us verification](../Verification/AboutStory/REPORT.md).

## Football companion and My Nashmi Card

Reuse the existing player and wardrobe for shopping reactions and a goal on successful cart additions. Keep the existing verified once-per-order SIUUU and Jordanian flag sequence. Use the paid order's item selections for its outfit and for a locally generated, optional fan souvenir. Allow the customer to customize a first name or nickname and export only the card artwork as a PNG. No downloadable catalog item, provider change or new dependency is involved. See the [companion verification report](../Verification/FanCard/REPORT.md).

## My Nashmi Card personalization

Keep the existing collectible layout and allow a number from 1 to 99 and three poses. Use the displayed top's configured journey tag for the collection name and accent colors, falling back to the first recognized purchased collection. Keep customization local to the customer's card view and share only the PNG. See [card personalization checks](../Verification/CardOptions/REPORT.md).
