# NASHMI university assignment coverage

The bilingual [All Products page](http://localhost:59580/products) is available from the main navigation. It lists the existing 60 products in four pages of 15 and uses the native product grid, product cards and pager.

| Requirement | Coverage | Evidence |
| --- | --- | --- |
| At least two categories with ten products each | Already implemented | Jerseys, Sportswear, Footwear and Accessories each have 15 published products. |
| Dedicated all-products page | Newly implemented | Verified the first and fourth pages and the total of 60. |
| Individual product details pages | Already implemented | Opened the Kelme Red Jersey from the new grid and confirmed its native size controls. |
| Product-name search | Already implemented in storefront search and newly available on All Products | Combined with the other filters in English and Arabic. |
| Price ascending and descending | Already implemented on native listings and newly available on All Products | The same six matches sorted from 39 to 49 JOD and from 49 to 39 JOD. |
| Color filter | Already implemented on native category listings and newly available on All Products | The Red filter uses the native color specification and includes multicolor products that contain red. |
| Price range filter | Already implemented on native listings and newly available on All Products | Verified 35–50 JOD and rejection of a 55–50 JOD range. The filter uses the price displayed on the product card. |
| Available products only | Newly implemented | Reads product stock and size combination stock, excluding backorders without physical stock. The combined filter ran against the live catalog. Every current product has stock, so exclusion of an out-of-stock product has no live fixture. |
| Discounted products only | Newly implemented | Found 28 distinct products covered by current product-specific coupon offers. The filter includes visible markdowns and labels offers requiring a code. The store currently has no automatic markdowns to exercise directly. |
| Combined filters, sorting and pagination | Newly implemented | Name, color, range, stock and discount filters returned six matching products with the same membership in either sort direction. The native pager retained the active discount filter. |
| Add and display cart products | Already implemented | Native cart and product actions retained. Audited the code paths. |
| Change quantities and remove products | Already implemented | Native cart update action retained. Audited the code path. |
| Calculate totals automatically | Already implemented | Native order total calculation service retained. Audited the code path. |
| Navigate to checkout | Already implemented | Native cart checkout action retained. Audited the code path. |
| PayPal integration | Already implemented | PayPal Commerce remains active in Sandbox alongside Check / Money Order. No payment was submitted. |

Coupon labels identify active public offers assigned to products or categories. The cart checks coupon eligibility and calculates the final savings. Order-wide coupons remain available through the existing cart and Offers page.

Read-only SQL snapshots matched for all four categories, 60 category mappings, 60 products, 315 variants, five discount records, four existing orders and four registered customers. The only activity detected in customer rows during verification was from guest sessions. No catalog or payment configuration was edited.

## Source files

- `Source/src/Presentation/Nop.Web/Controllers/NashmiCatalogController.cs`
- `Source/src/Presentation/Nop.Web/Infrastructure/NashmiCatalogRoutes.cs`
- `Source/src/Presentation/Nop.Web/Models/Catalog/NashmiCatalogModel.cs`
- `Source/src/Presentation/Nop.Web/Themes/Nashmi/Views/NashmiCatalog/Index.cshtml`
- `Source/src/Presentation/Nop.Web/Themes/Nashmi/Views/Shared/_NashmiNavigation.cshtml`
- `Source/src/Presentation/Nop.Web/Themes/Nashmi/Views/Shared/_ProductBox.cshtml`
- `Source/src/Presentation/Nop.Web/Themes/Nashmi/Content/css/all-products.css`
- `Source/src/Presentation/Nop.Web/Themes/Nashmi/Content/css/campaign.css`

## Build and verification scope

`dotnet build Source/src/NopCommerce.sln -c Debug --no-restore -m:1 -nodeReuse:false -v:minimal` passed. The final build reported zero warnings and zero errors. The first build surfaced the existing generated VAT client warning `CS0108`. No changes were needed in that code. The rebuilt storefront ran on port 59580, and the browser checks focused on the new catalog. Cart mutations, checkout submission and payment were left for manual acceptance.
