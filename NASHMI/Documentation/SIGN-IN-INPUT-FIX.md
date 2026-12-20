# NASHMI sign-in input fix

The NASHMI base stylesheets set the legacy `.inputs` wrapper to `font-size: 0`. The theme's inherited control typography passed that size to sign-in fields. Browser hit testing reached enabled, writable inputs. The affected browser delivered keydown and keypress without text insertion. Isolating scripts and styles reproduced the failure on the styled form without theme JavaScript. The password visibility control occupied only its intended target. The browser console showed no errors during diagnosis.

`Source/src/Presentation/Nop.Web/Themes/NASHMI/Content/css/storefront.css` now gives the sign-in text, email, telephone and password controls the existing base typography token. This is the only production file change. The theme's existing layout, authentication, and PayPal configuration remain in place.

- Desktop Chrome accepted printable keys, Tab navigation and paste in both English inputs. The Arabic page accepted printable keys and Tab navigation in both fields. A deliberately invalid submission displayed the native incorrect-credentials message in Chrome.
- Separate authenticated HTTP checks used existing development fixtures. Administrator login returned to the PayPal Sandbox configuration page. Customer login opened the account page and PayPal administration access was denied. Successful credential submissions were verified over HTTP.
- Temporary diagnostic files were removed and the shared head view was restored byte for byte.
