# NASHMI Architecture

## Current baseline

The independent workspace contains the nopCommerce 5.00.2 source under `Source/src/`, targeting `net10.0`. `Nop.Web` is the storefront/admin host; `Nop.Core`, `Nop.Data`, and `Nop.Services` provide core contracts and persistence/business services. Themes are under `Source/src/Presentation/Nop.Web/Themes/`. The source includes DefaultClean and Joy. `ThemeableViewLocationExpander` searches the selected theme views before default storefront views. A theme's `theme.json` declares metadata and RTL support.

## Storefront design

Create an independent `Nashmi` theme in `Source/src/Presentation/Nop.Web/Themes/Nashmi`. Override only necessary storefront Razor views and style existing screens. Use native controllers, view models, routes, validation, and commerce services. Preserve widget zones and JavaScript hooks when overriding. Build reusable design tokens/components in theme CSS, with RTL support and responsive breakpoints. Admin remains the native admin UI, except plugin settings pages when required.

Candidate surfaces: shared head/root/header/footer, home, product box, category/listing, product detail, and Topic/content pages. Confirm exact view names against the copied source before Phase 3. Do not begin theme implementation in Phase 1A.

## Catalog and commerce

Store four collections as managed catalog categories; product records, descriptions, stories, images, attributes, stock, and prices remain in nopCommerce. Use built-in localization, currency, customer roles, discounts, gift cards/vouchers, shipping, payment, cart, wishlist, checkout, order history, and administration where suitable. Avoid new entities or database schema unless a later approved design proves necessary.

## Roles, privacy, and security

Use native Administrators and Registered roles as the only business-facing types; preserve Guest and required system roles. Keep this a single-store deployment. Rely on server-side authorization and nopCommerce customer ownership checks for account/order data; a hidden UI is not access control. Do not add vendor/seller workflows.

## AI plugin (later phase)

Implement `Nop.Plugin.Widgets.NashmiAI` independently from core. A storefront widget provides the bilingual chat UI; a server-side plugin controller/service validates requests, obtains current catalog data through nopCommerce services, and supplies a bounded product context to the chosen provider. Return validated product IDs/URLs and re-check prices/availability from the catalog before presenting them. Never let model text establish a price, stock level, product, or discount. Store provider credentials outside source control and browser code. Add configurable provider settings, rate limits, safe error handling, privacy-aware logging, and admin configuration. Provider/model selection and privacy retention rules remain undecided.

## Data and environments

Development SQL endpoint is localhost; proposed DB name `NASHMI_Development`, Windows auth. Phase 1A connected read-only to `master`, found no database with that name, and did not create or migrate anything. Keep secrets out of documents and source control. Phase 1B will install only after explicit approval and a reviewed setup procedure.

## Change discipline

The downloaded source remains read-only; build/restore operate on the workspace copy. Prefer theme/plugin extension points. Any core change needs a documented reason and separate approval. Do not overwrite existing assets or files; do not commit/push without explicit approval.
