# NASHMI checkout address fix

The base LTR and RTL stylesheets assign `font-size: 0` to the legacy `.inputs` wrapper. The theme's `font: inherit` rule passed that size to billing and shipping controls. Before the fix, the focused billing field was enabled and writable. Pointer hit testing returned the input itself and the console showed no errors. A real key sequence left the field empty at a computed size of `0px`.

The theme positioned required asterisks on top of controls. The checkout address partial also reused the same state required-marker and loading IDs in both forms. Switching the shipping country to Jordan removed the province options but left the shipping asterisk visible. Selecting from the old state list while the country request was in flight could cause the response to clear the selection.

## Files

- `Source/src/Presentation/Nop.Web/Themes/Nashmi/Content/css/edition.css` gives checkout address fields a readable font size and consistent height, border, padding and focus treatment. It caps the form width, aligns labels with direction-aware CSS, and puts required markers next to labels. Autofilled inputs use the theme's existing text and background colors.
- `Source/src/Presentation/Nop.Web/Views/Shared/_CreateOrUpdateAddress.cshtml` derives state indicator and loading IDs from the already-prefixed state field ID. The native country lookup, form field names, validators and checkout actions still handle submission.
- `Source/src/Presentation/Nop.Web/wwwroot/js/public.countryselect.js` disables the checkout state selector during loading, cancels superseded lookups, and makes repeated event registration safe.

## Verification

- Chrome accepted keyboard entry at a computed font size of `15px`. Fields measured 46 pixels high with a visible focus outline. Country dropdowns and required markers occupied separate rows in English and Arabic. Arabic text entry was also checked directly. Autofill color rules were checked in source. A saved address profile was not used.
- The native incomplete-address validation kept checkout on billing. Completed English and Arabic forms both reached shipping methods. The shipping selector included the exact saved billing address, and a read-only SQL check matched the submitted billing and shipping values. Selecting the United States loaded its states. Selecting Jordan hid the shipping state marker when its options cleared.
- A focused JavaScript check verified that a pending request disables state selection, a newer country selection aborts the old request, and the latest response re-enables the selector. The final browser build also accepted a state selection after loading.
- Both temporary guest addresses and the cart line were removed through the native storefront. All 11 existing addresses remained. Product, category, discount, variant and order checks matched the prior snapshots. The customer table reported ordinary guest and account activity during this window. The checkout test used a guest session and made no existing-account edits.
- PayPal Commerce and Check / Money Order are still active. PayPal remains in Sandbox. Verification stopped at shipping methods and created no order or payment.

The Debug solution build and the final Debug `Nop.Web` build passed with zero warnings and zero errors. `node --check` passed for the updated country selector script.
