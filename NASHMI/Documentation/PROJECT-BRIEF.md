# NASHMI | نشمي — Project Brief

## Purpose

Build a premium, bilingual Jordanian football fan-merchandise store on nopCommerce 5.00.2. NASHMI tells the story of the national team's historic World Cup qualification, Asian Cup ambitions, and future journey. It is an independent merchandise brand, not an official federation or tournament shop.

**Brand:** NASHMI | نشمي  
**Slogan:** الحلم لا ينتهي بالتأهل  
**Brand message:** من الأردن بدأ الحلم، وإلى العالم تستمر الحكاية.

Every collection and product should communicate identity, ambition, memory, or belonging.

## Product collections

Exactly four primary collections; each must contain at least 15 distinct physical products (60 total minimum). Product size/color variants do not count as separate products.

| Collection | Arabic | English | Story |
|---|---|---|---|
| 2026 | كتبنا التاريخ | THE HISTORY | Celebrate Jordan's historic first World Cup qualification. |
| 2027 | نحو المجد | THE GLORY | Jordan's ambition to win the Asian Cup in Saudi Arabia. |
| 2030 | الحلم مستمر | THE FUTURE | The next generation and ambition to qualify for the 2030 World Cup. |
| Forever | أنا نشمي | THE IDENTITY | Jordanian identity, loyalty, pride, and belonging. |

## Product direction

Physical merchandise may include jerseys, T-shirts, hoodies, jackets, scarves, caps, flags, mugs, medals, bracelets, bags, artwork, footballs, phone cases, and gift boxes. Each product needs its own identity and catalog-managed price, stock, bilingual content, images, and story. Favor meaningful graphic design over excessive printed text; use subtle gold details, Jordanian flag colors, seven-pointed stars, Petra-inspired graphics, and cultural geometric patterns where approved. Selected designs may have original trophy-inspired art or restrained year/ROAD TO 2030 marks. Jersey photography should show front, back, side, and details when available.

The supplied nashamafanmark.pdf is intended as a shared secondary motif, subject to permission. Preserve its artwork/proportions and do not use until rights are confirmed. Concept merchandise must not be described as an official national-team uniform. No unlicensed FIFA, AFC, federation, manufacturer, trophy, or other third-party branding.

## Users and administration

Two business-facing account types only:

- **Admin:** native nopCommerce Administrators role; manages products, categories, imagery, inventory, pricing, customers, orders, discounts/vouchers, store settings, content, AI configuration, and reports.
- **User:** native Registered role; account, browse/search/filter, wishlist, cart, coupons, checkout, order history/details, and NASHMI AI.

Preserve required internal roles such as Guests. Guests can browse without becoming another business-facing account type. This is a single-store business, not a marketplace. Enforce server-side authorization and customer data isolation.

## Pages

Home; All Products; four collection pages; Product Details; Search Results; Cart; Wishlist; Checkout; Login; Register; My Account; My Orders; Order Details; Order Confirmation; Our Story; About Us; Contact Us; FAQ; Privacy Policy; Terms and Conditions.

## Homepage content

Match the approved mockup: branded header/logo, Arabic/English selector, navigation, search, account/wishlist/cart access, cinematic hero and slogan, four collection cards, featured catalog products, Jordan football journey timeline, brand story, service highlights, newsletter, footer, and floating NASHMI AI assistant. Prices and products must come from the live catalog.

## Commerce

Use native nopCommerce products, categories, attributes/variants, inventory, cart, wishlist, checkout, customer accounts, orders, shipping, payment methods, and discounts. Proposed demo codes (not yet configured): `NASHMI10` 10%; `HISTORY2026` 15%; `ASIA2027` 20%; `DREAM2030` 10%; `JORDAN` 5 JOD. Use safe test payment methods until real payment integration receives separate approval. JOD is the store currency.

## NASHMI AI (later phase)

A functional bilingual assistant, **NASHMI AI | رفيق النشمي**, delivered as an independent nopCommerce plugin. It should recommend actual published products, honor current prices/availability and budgets, suggest gifts and collections, explain product stories, provide valid links, and avoid invented products or discounts. Keep provider calls and keys server-side; validate input, rate-limit, handle failures, and respect privacy. It is not a static mockup.

## Platform

- nopCommerce 5.00.2 source, ASP.NET Core/C#, Razor, HTML/CSS/JavaScript; target .NET 10.
- SQL Server localhost; proposed development DB `NASHMI_Development`, Windows Authentication. Phase 1A verified connection to `master` and that this database name is currently unused. No database created.
- Arabic RTL and English LTR; JOD.
- Prefer theme overrides and plugin extension points. Preserve core and native admin/business behavior.

## Exclusions

No music/audio/ringtones; no digital merchandise/downloads; no fifth collection; no multi-vendor features or extra business roles; no unnecessary frameworks; no unapproved core modifications; no deployment until separately approved.
