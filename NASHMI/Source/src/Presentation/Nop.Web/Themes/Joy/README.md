# FoxNetSoft Joy - theme for nopCommerce 5.00

A free, cheerful storefront theme by FoxNetSoft for shops that sell **toys, educational products, children's
clothing and baby accessories**: pastel sky blue and peach, rounded friendly shapes, chunky "toy block" buttons,
sticker badges and an original set of drawn illustrations (clouds, stars, a sun, a block tower, a robot and a
bear). It works on its own; the optional companion plugin **FoxNetSoft.ThemeJoy** ("Joy Theme Settings") adds the
colour presets, layout options, the top bar text, the hero picture, the feature ticker, "shop by age" pills, gift
guides, promo cards, the safety note, the footer text and custom CSS.

## Install

1. Admin > Configuration > Local plugins > **Upload plugin or theme**, choose `foxnetsoft.themejoy.zip`.
   It contains the theme (`Themes\Joy`) and the plugin (`Plugins\FoxNetSoft.ThemeJoy`).
   Without the upload: copy the folder `Joy` to `<site>\Themes\` (and the plugin folder to `<site>\Plugins\`).
2. Admin > Configuration > Settings > General settings > **Store theme**: choose *FoxNetSoft Joy*
   (per store in a multi-store installation). Restart the application once after copying the files.
3. Optional: install *Joy Theme Settings* in Local plugins and set the theme up on its configure page
   (FoxNetSoft > Joy theme > Settings). No serial number is needed: the theme and the plugin are free.
4. Click through the home page, a category, a product, the cart and the checkout once.

The theme has `"SupportRTL": true`: one stylesheet serves left-to-right and right-to-left languages.

## What the theme changes

Views overridden (each started as a copy of the nopCommerce 5.00 default view; every widget zone, id, class and
script hook of the default view is kept):

| View | Change |
|---|---|
| `Views/_ViewImports.cshtml` | copy of `Views/_ViewImports.cshtml` of nopCommerce |
| `Views/Shared/Head.cshtml` | one stylesheet (`styles.css`) for LTR and RTL; Swiper and jQuery UI CSS as the default theme |
| `Views/Shared/_Root.cshtml` | header wrapper (sticky), back-to-top bubble, `joy.js` |
| `Views/Shared/_Header.cshtml` | peach top bar, main bar with the logo, **the main menu as pastel pills** (the same element is the drawer on phones), round bubble buttons, a search row that drops down from the search bubble |
| `Views/Shared/Components/HeaderLinks/Default.cshtml` | round bubble buttons with counter stickers, account menu |
| `Views/Shared/Components/Footer/Default.cshtml` | newsletter card with the bear mascot, wavy sky footer, payment pills, credits |
| `Views/Shared/_ProductBox.cshtml` | card with a pastel picture tile, sale sticker (saving in %), "New", age badge (when the model carries it), zone `joy_productbox_badges` |
| `Views/Home/Index.cshtml` | hero, Joy zones, "Shop by category" and "Brands kids love" sections |
| `Views/Product/ProductTemplate.Simple.cshtml` | age chip, facts card, peach buy box, **Safety & age** panel, "About this product" card |
| `Views/Product/_Availability.cshtml` | class `stock--out` on an out-of-stock product |

Everything else (category, search, cart, checkout, account, blog, topics, ...) is styled by CSS only.

## Home page

In this order: `home_page_top`, `joy_home_hero` (sliders), the **hero**, the **feature ticker** (`joy_home_usp`),
**shop by age** (`joy_home_age`), **shop by category** (the home page categories on pastel tiles), filter-level
search, **gift guides** (`joy_home_gifts`), featured products, **promo cards** (`joy_home_promo`), best sellers,
**brands kids love**, `home_page_bottom`.

- **Hero**: the topic **HomepageText** (Admin > Content management > Topics) on a sky panel. Its title is the big
  heading, its body the text. Two classes make it look like the preview:
  `<p class="joy-eyebrow">Spring sale - up to 30% off</p>` (a small label shown above the title) and
  `<a class="joy-button" href="/toys">Shop now</a>` (the orange button). The oval window shows the theme's own
  illustration (`Content/images/joy/hero-scene.svg`), or the hero picture set in the companion plugin.
- **Brands kids love**: nopCommerce's manufacturer navigation shown as pills. How many: Configuration > Settings >
  Catalog settings > "Number of manufacturers to display" (the companion plugin can hide the block).

## Theme-specific features

| Feature | How |
|---|---|
| Colourful collections | categories, sub-categories (round bubbles), product cards and menu pills get pastel tints that cycle (`--joy-tint-1..6`) |
| Shop by age | companion plugin: up to 6 pills (title + link) on the home page and optionally on category pages (`categorydetails_top`). Link each pill to a category filtered by an "Age" specification attribute option, e.g. `/toys?specs=12` |
| Age chip / age badge | from the specification attribute named in the plugin setting "Age attribute names" (default: Age, Age range, Recommended age, Ages) - on the product page always; on product cards the companion plugin adds it (setting "Show age badges on product cards", zone `joy_productbox_badges`), and the card's own badge is used where nopCommerce fills the card's specifications |
| Safety & age panel | product page: the age and safety specification attributes (names configurable in the plugin, English defaults without it) and the plugin's safety note (zone `joy_product_safety`); hidden when empty |
| Gift guides, promo cards, feature ticker | companion plugin blocks, styled by the theme |
| Friendly illustrations | `Content/images/joy/*.svg`: cloud, star, sun, hero scene, robot and bear mascots, shield, squiggle, wave, six age icons - original art drawn for Joy |

The theme reads the two attribute-name settings by key (`themejoysettings.ageattributenames`,
`themejoysettings.safetyattributenames`) through nopCommerce's `ISettingService`; it never references the plugin's
code, so it renders without the plugin.

## Widget zones added by Joy

| Zone | Where |
|---|---|
| `joy_header_topbar` | top bar, start side (companion plugin: top bar text) |
| `joy_home_hero` | home page, after `home_page_top` (sliders: FoxNetSoft SliderManager, nop's Swiper widget) |
| `joy_home_usp` | home page, below the hero (companion plugin: feature ticker) |
| `joy_home_age` | home page, below the ticker (companion plugin: shop by age) |
| `joy_home_gifts` | home page, after the categories (companion plugin: gift guides) |
| `joy_home_promo` | home page, between featured products and best sellers (companion plugin: promo cards) |
| `joy_footer_about` | footer, first column (companion plugin: footer text) |
| `joy_product_safety` | product page, inside the Safety & age panel (companion plugin: safety note) |
| `joy_productbox_badges` | product card, inside the badge area (for sticker plugins) |

## Customising

Everything reads CSS custom properties defined in `:root` at the top of `Content/css/styles.css`.
Override them in the plugin's *Custom CSS* field, or in a small stylesheet of your own:

```css
:root {
  --joy-primary: #f7932f;          /* buttons, active pills (dark ink text on it) */
  --joy-primary-hover / --joy-primary-soft / --joy-primary-deep (3-D button edge, selected borders)
  --joy-on-primary: #24170c;
  --joy-accent: #d0336a;           /* sale stickers, counters */
  --joy-on-accent: #ffffff;
  --joy-sky / --joy-sky-2 / --joy-peach      /* hero, banners, footer, top bar, buy box */
  --joy-tint-1 ... --joy-tint-6              /* pastel tiles: sky, peach, mint, lilac, lemon, rose */
  --joy-bg / --joy-surface / --joy-surface-2 / --joy-border
  --joy-text / --joy-text-muted / --joy-link / --joy-price
  --joy-radius-sm / -md / -lg / -xl, --joy-shadow-1 / -2, --joy-edge
  --joy-font / --joy-font-heading, --joy-fs-base ... --joy-fs-3xl
  --joy-container: 1320px;  --joy-grid-min: 250px;
}
```

Classes on `<html>` (set by the plugin, or by hand in a custom layout):
`joy-preset-bubblegum|meadow|lavender|crayon` (sunny is the default), `joy-sticky-header`,
`joy-container-1200|1440|full`, `joy-corners-soft|bubbly`, `joy-font-geometric|humanist|system`,
`joy-grid-3|5`, `joy-hide-payments`, `joy-hide-brands`, `joy-hide-safety`. `html[data-joy-preset="meadow"]` works too.

Fonts: the default "Rounded" stack uses a rounded font when the visitor's device has one (SF Pro Rounded, Nunito,
Varela Round, Quicksand, Arial Rounded MT, Comfortaa) and the system font otherwise. Nothing is downloaded.

Images: replace `Content/images/logo.png` (or upload a logo in General settings), the payment marks in
`Content/images/payments/*.svg` (neutral text badges - use the official marks your payment provider allows), the
icons in `Content/images/icons/*.svg` (24 x 24, used as CSS masks) and, if you like, the illustrations in
`Content/images/joy/`.

## Files

```
theme.json, preview.jpg
Content/css/styles.css   all styles (tokens, presets, components, pages, plugin skins, RTL)
Content/css/print.css    printed order details
Content/js/joy.js        sticky header, search drop-down, menu row fit, drawer, mega menu, counters,
                         feature ticker, back to top, mobile buy bar (no dependencies)
Content/images/          logo, icons, payment marks, loading spinner, joy/ illustrations
Views/                   the overrides listed above
```

## Notes

- Motion: the ticker moves only when it does not fit in one row, has a pause button and stays still for visitors
  who ask for reduced motion (WCAG 2.2.2); the hero stickers float gently, also off with reduced motion.
- The plugin writes a small inline `<style>` (custom colours, hero picture, custom CSS) into the head. A store with a
  strict Content-Security-Policy must allow it (nonce or `style-src 'unsafe-inline'`). The presets need no inline code.
- "Powered by nopCommerce" stays in the footer as the nopCommerce licence requires, unless the store has a
  copyright removal key.
- "Designed by FoxNetSoft" (a `nofollow` link) can be removed with *Hide theme developer* on the plugin's
  configure page, card Footer.
- Grouped products use nopCommerce's own product template (no Safety & age panel there).
