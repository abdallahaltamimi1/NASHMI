# Phase 2A.1 — NASHMI Approved Homepage & Brand Identity

Continue development of the existing NASHMI e-commerce project using the newly approved homepage design and brand identity.

The attached homepage mockup, approved Arabic logo, and three Jordan national team jersey images are the primary visual references.

## 1. Existing project environment

- Project root: `C:\Projects\NASHMI`
- Source: `C:\Projects\NASHMI\Source`
- Solution: `C:\Projects\NASHMI\Source\src\NopCommerce.sln`
- Framework: nopCommerce 5.00.2 / .NET 10
- Startup project: Nop.Web
- Launch profile: Nop.Web
- SQL Server: localhost
- Database: NASHMI_Development
- Windows Authentication
- Storefront: http://localhost:59580/
- Administration: http://localhost:59580/Admin

Inspect the existing Phase 2A implementation before making changes.

Build upon the existing NASHMI theme. Do not restart the project from scratch or create another project copy.

## 2. Approved brand identity

Brand name: **نشمي**

The approved logo must use the Arabic name only.

Use the exact attached approved logo, including:

- Red Arabic نشمي lettering.
- Golden crown.
- Jordanian flag-inspired elements.
- White seven-pointed Jordanian star.
- Golden decorative accents.
- Official slogan: الحلم لا ينتهي بالتأهل

Do not replace the approved logo with another design.

Prepare appropriate transparent, responsive, and simplified logo assets while preserving the approved visual identity.

If the original approved asset is unavailable, report the missing asset rather than inventing a replacement.

English slogan:

THE DREAM DOESN'T END WITH QUALIFICATION.

## 3. Approved color palette

- Black: #000000
- White: #FFFFFF
- Jordanian green: #007A3D
- Jordanian red: #CE1126
- Premium gold: #D4AF37

Use gold to represent achievement, ambition, excellence, and premium collections.

Whenever the Jordanian flag is displayed, preserve its correct colors, proportions, and white seven-pointed star inside the red triangle.

Do not use a red or golden star as a replacement for the white star inside the Jordanian flag.

## 4. Homepage design

Implement the homepage to closely match the attached approved visual mockup.

The website should look like a premium, professional Jordanian sports e-commerce store, not a generic nopCommerce installation or a simple informational landing page.

### Section A — Top utility bar

Use a slim black utility bar containing:

- Arabic and English language selector.
- Jordanian dinar currency selector.
- Order tracking.
- Customer assistance.

Connect these controls to supported existing functionality. Do not create non-functional controls.

### Section B — Main header

Create a clean white header containing:

- The approved Arabic نشمي logo.
- Professional product search field.
- Customer account icon.
- Login and registration access.
- Wishlist icon and counter.
- Shopping cart icon and counter.

Use consistent, modern icons and responsive alignment.

### Section C — Navigation

Create a black navigation bar with exactly four main product categories:

1. Jerseys — القمصان الرياضية
2. Sportswear — الملابس الرياضية
3. Footwear — الأحذية الرياضية
4. Accessories — الإكسسوارات الرياضية

Include the Home page link.

Use red to highlight the active navigation item.

Do not introduce additional main product categories.

### Section D — Main hero banner

Create a premium cinematic sports hero banner inspired by the approved mockup.

Include:

- The three supplied Jordan national football team jerseys.
- The original white jersey with red shoulder patterns.
- The original black jersey with gold details.
- The original red jersey with white shoulder patterns.
- Jordanian flag with a white seven-pointed star.
- Football stadium atmosphere and lighting.
- Petra as a Jordanian cultural landmark.
- The approved نشمي branding.
- Golden headline: الحلم لا ينتهي بالتأهل
- English slogan in the English layout.
- Golden Shop Now button.
- Responsive banner layout.

Preserve the supplied official jersey designs, including their existing Jordan crest and Kelme branding.

Do not redesign the official jerseys or replace them with generated alternative jerseys.

Use the supplied images as the visual source. If higher-resolution assets are required, report this limitation.

If implementing a carousel, make its controls functional and accessible.

### Section E — Shop by Category

Display exactly four large visual category cards:

**Jerseys — القمصان الرياضية**
- Jordan national team jerseys.
- NASHMI exclusive commemorative jerseys.

**Sportswear — الملابس الرياضية**
- Hoodies.
- Tracksuits.
- Jackets.
- Training clothing.

**Footwear — الأحذية الرياضية**
- Football boots.
- Training shoes.
- Sports sneakers.

**Accessories — الإكسسوارات الرياضية**
- Caps.
- Scarves.
- Sports bags.
- Water bottles.
- Fan accessories.

Use premium product photography, dark backgrounds, subtle golden borders, and clear category names.

Category cards must connect to actual nopCommerce category routes when the catalog is available.

### Section F — Our Journey | رحلتنا

Preserve the four storytelling collections as a separate homepage section.

These are collections, NOT main product categories.

**2026 — كتبنا التاريخ**
- Achievement and historical qualification.
- Golden visual identity.
- Celebratory stadium atmosphere.

**2027 — نحو المجد**
- Ambition and determination.
- Red visual identity.
- Supporters and football atmosphere.

**2030 — الحلم مستمر**
- Hope and future aspirations.
- Green visual identity.
- Sunrise, horizon, and forward movement.

**Forever — للأبد، أنا نشمي**
- National pride and belonging.
- Black and gold visual identity.
- Jordanian heritage and Petra.

Each collection should have a distinctive image and visual story.

Use supported nopCommerce mechanisms for future collection filtering without introducing unnecessary core changes.

### Section G — Featured Products

Prepare a professional dynamic featured-products section.

Each product card must support:

- Product image.
- Product name.
- Price in JOD.
- Existing discount price functionality.
- Wishlist.
- Add to cart.
- Genuine product ratings.
- Product details link.
- Product availability.
- Optional special edition label.

Do not hardcode fake product records, prices, reviews, ratings, stock quantities, or sales statistics.

If the catalog is empty, handle the empty state gracefully.

### Section H — Gold Edition

Prepare an optional premium promotional section for selected golden commemorative products.

Gold Edition is a collection or promotional section, not a fifth main product category.

Use black and metallic gold with sophisticated visual details.

### Section I — Store benefits

Prepare a clean service-information section supporting:

- Shipping.
- Customer support.
- Returns.
- Product quality information.

Do not publish unapproved shipping promises, return periods, authenticity guarantees, or service claims.

### Section J — Footer

Create a professional black footer containing:

- Approved Arabic نشمي logo.
- Brand slogan.
- About us.
- Contact us.
- Customer service.
- Account links.
- Order history.
- Wishlist.
- Privacy policy.
- Terms and conditions.
- Shipping and returns.
- Newsletter subscription.
- Social media links.
- Jordanian flag-inspired decorative elements.

Preserve existing nopCommerce footer functionality.

Only display verified social media destinations.

## 5. Future catalog requirements

The approved catalog plan contains exactly 60 products:

- 15 Jerseys.
- 15 Sportswear products.
- 15 Footwear products.
- 15 Accessories.

There will be two distinct product design directions:

### Official Jordan Jerseys

Preserve the original designs of the three supplied Jordan national team jerseys.

Do not represent independent products as official licensed merchandise.

### NASHMI Exclusive Products

Future exclusive products must use the approved Arabic نشمي logo and meaningful visual designs representing:

- Dreams.
- Hope.
- Achievement.
- Ambition.
- Determination.
- Jordanian pride.
- National belonging.

Use Jordanian flag colors and selected metallic gold accents.

Combine three product design styles:

- Minimal: elegant and suitable for everyday use.
- Bold: strong national and sporting graphics.
- Premium: sophisticated golden commemorative designs.

Prioritize meaningful artwork, patterns, and illustrations over excessive text.

Use original designs inspired by Jordanian heritage, Petra, football, mountains, sunrise, and the seven-pointed star.

Do not implement the full 60-product catalog during this phase.

## 6. Arabic and English support

Support complete Arabic RTL and English LTR layouts.

- Correct text direction.
- Professional Arabic typography.
- Localized navigation.
- Localized product category names.
- Localized buttons and messages.
- Responsive header and footer.
- JOD currency formatting.

Keep the approved Arabic نشمي logo in both language versions.

Use existing nopCommerce localization functionality.

## 7. Responsive design

Verify the design on:

- Desktop.
- Laptop.
- Tablet.
- Mobile.

Ensure:

- Responsive navigation.
- Functional mobile menu.
- Responsive hero images.
- Readable text.
- Correct image proportions.
- No horizontal overflow.
- Accessible buttons and forms.
- Optimized image loading.
- Consistent spacing.

Do not implement the homepage as one large static screenshot.

Build actual HTML, Razor views, CSS, responsive components, and functional nopCommerce integrations.

## 8. Administration dashboard — mandatory preservation

Do not redesign or modify the original nopCommerce administration dashboard.

Preserve all existing:

- Dashboard features.
- Administration menus.
- Product management.
- Category management.
- Customer management.
- Inventory.
- Orders.
- Discounts.
- Reports.
- Settings.
- Shipping configuration.
- Payment configuration.
- Plugins.
- Permissions.
- Authentication and authorization.

Use the existing administrator and customer access model.

Preserve required built-in nopCommerce system roles.

Do not introduce unnecessary custom roles or a separate authentication system.

All storefront content and products should remain manageable through supported administration features wherever possible.

## 9. Visual Studio startup

Preserve the recently fixed startup configuration.

Opening:

`C:\Projects\NASHMI\Source\src\NopCommerce.sln`

And pressing F5 or Ctrl+F5 must run the updated NASHMI project at:

http://localhost:59580/

Do not redirect to port 59579 or the original Downloads project.

Do not introduce another application or database.

## 10. Strict implementation restrictions

- Do not reinstall nopCommerce.
- Do not create another project copy.
- Do not delete or recreate the database.
- Do not modify existing administrator credentials.
- Do not expose secrets.
- Do not modify authentication logic.
- Do not remove existing nopCommerce functionality.
- Avoid modifying nopCommerce core files.
- Preserve the original theme.
- Continue using the existing NASHMI custom theme.
- Do not implement AI features yet.
- Do not implement new payment or shipping integrations.
- Do not create the full product catalog yet.
- Do not introduce unnecessary database migrations.
- Do not commit, merge, push, or deploy.

## 11. Verification

After implementation:

1. Run Debug and Release builds.
2. Verify the updated homepage at localhost:59580.
3. Verify that the approved Arabic logo is displayed.
4. Verify the three supplied Jordan jerseys appear correctly.
5. Verify the Jordanian flag and white seven-pointed star.
6. Verify the four approved category cards.
7. Verify the four storytelling collections.
8. Verify Arabic RTL and English LTR.
9. Verify desktop and mobile responsiveness.
10. Verify navigation, search, wishlist, and shopping cart.
11. Verify login and registration.
12. Verify administrator authentication.
13. Verify original administration dashboard functionality.
14. Verify existing database connectivity.
15. Check missing images, browser console errors, and broken links.
16. Verify Visual Studio startup configuration.
17. Capture actual desktop and mobile homepage screenshots.
18. Compare the implementation against the attached approved homepage mockup.

Do not claim that browser or visual verification passed if browser access is restricted.

Clearly report passed, failed, and unexecuted tests.

## 12. Deliverables

Provide:

- Implementation summary.
- Created and modified files.
- Actual homepage screenshots.
- Mobile screenshots.
- Comparison against the approved mockup.
- Debug and Release build results.
- Functional verification results.
- Known limitations.
- Missing assets, if any.
- Rollback instructions.
- Confirmation that the original administration dashboard remains intact.

Create the report:

`C:\Projects\NASHMI\Documentation\PHASE-2A1-REPORT.md`

Leave the updated project ready to run directly from Visual Studio.

Stop after completing Phase 2A.1 and wait for my approval before implementing Phase 2B — the 60-product catalog.