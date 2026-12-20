# Phase 4.1 — PayPal Sandbox preparation

The local store remains on Check/Money Order. PayPal Commerce is built and visible in the native Local plugins list as uninstalled and inactive. PayPal registration is blocked by SMS verification, so genuine credentials, live Sandbox connectivity, buyer approval, capture and webhook delivery are pending. No PayPal request or transaction was sent during this phase.

## Compatibility and checkout

NASHMI runs nopCommerce **5.00.2** on **.NET 10**. The bundled PayPal Commerce plugin is **5.00.7** and declares compatibility with **5.00**. The running server discovered it in Administration. The localized catalog, prices, stock, discounts and order records remain in JOD. PayPal supports USD and does not list JOD. Changing nopCommerce’s primary currency would change the meaning of existing prices. [nopCommerce currency configuration](https://docs.nopcommerce.com/en/getting-started/configure-payments/advanced-configuration/currencies.html) · [PayPal currency codes](https://developer.paypal.com/reference/currency-codes)

The PayPal payment option uses the existing nopCommerce checkout and PayPal wallet flow. It takes the final native JOD total after discounts, shipping and tax, multiplies it by the configured USD-per-JOD rate and rounds once to two USD decimals, with midpoint values rounded away from zero. PayPal receives the payable amount without an optional line-item breakdown. The shopper’s order continues to show the native JOD breakdown, including discounts. The order stores the JOD total, rate and PayPal order binding so a cart change or an unrelated approval cannot settle the wrong amount.

The plugin sends payment API requests only to the PayPal Sandbox host. The payment option requires a Development process, an explicit opt-in, a configured rate, genuine Sandbox credentials and a Sandbox webhook subscription that the API returns successfully for that app. It also requires activation through nopCommerce. The secret comes from the application process environment. The plugin configuration screen reports status without redisplaying credentials. Local installation no longer automatically activates PayPal or its storefront widgets. [PayPal REST authentication and endpoints](https://developer.paypal.com/api/rest/integration)

Buyer approval and capture are separate. The plugin checks the USD amount, order binding and merchant before proceeding. It marks the native order paid only after a matching completed capture. Capture calls use a stable idempotency key. The webhook handler verifies the event signature, fetches the bound PayPal order and checks the recorded quote before updating a pending order. A capture failure leaves the order pending for review. Express buttons, recurring payments, advanced cards and online refunds are outside this preparation. [PayPal request idempotency](https://developer.paypal.com/api/rest/requests/) · [PayPal webhook security](https://developer.paypal.com/security-guidelines)

## Verification

| Check | Result |
| --- | --- |
| PayPal Commerce plugin, Debug and Release | Both passed with zero warnings and errors. Checked the plugin against the existing nopCommerce project outputs. |
| Automated mock and local unit checks | 32 passed. In-memory HTTP responses covered create, approve and capture, invalid currency or amount, merchant and order binding, pending and failed responses, unavailable credentials, webhook readiness, and idempotency. No credentials were supplied, no socket was opened by the mock handler, and no orders were created. |
| Running NASHMI verification | Nine checks passed. Verified native plugin discovery and inactive status, Check/Money Order availability, a 404 on the PayPal checkout route, native checkout entry, and the 5 JOD cart discount. |
| Existing storefront regression | 242 checks passed, covering catalog, localization, account, cart, wishlist and administration. |
| Database preservation | All 60 products, four categories, prices, stock, attribute combinations and picture mappings matched the baseline. The order count stayed at two, both prior cancelled development tests. No PayPal settings, credentials, schema or order records were written. |
| Actual PayPal Sandbox | Pending genuine merchant credentials and separate approval for a Sandbox test. The mocked checks do not confirm OAuth credentials, SDK rendering, buyer approval, capture, or webhook delivery on PayPal. |

Dependencies and verification are documented in `Verification/Phase4.1/` with focused scripts, build logs and snapshots. Re-run the offline mock suite with `dotnet run --project Verification/Phase4.1/MockChecks --no-restore` after building the Debug plugin into `Verification/Phase4.1/build/Debug`.

## Remaining setup after SMS verification

1. In the PayPal Developer Dashboard, use the **Sandbox** tab to create or select an app owned by a Sandbox business account. Use that app’s Client ID and Client Secret and the associated Sandbox merchant’s PayPal Merchant ID. Keep test buyer credentials separate from the app credentials. [PayPal Sandbox accounts and app setup](https://developer.paypal.com/platforms/create-account)
2. For a later authorized Sandbox test, register the app’s **Payment capture completed** webhook at the approved HTTPS callback ending in `/Plugins/PayPalCommerce/Webhook`. PayPal must be able to reach the callback. Localhost alone cannot receive PayPal webhook deliveries. No callback was published during this phase. [PayPal webhook security](https://developer.paypal.com/security-guidelines)
3. Supply these variables only to the Development process that will host the test. Use a secret manager or masked PowerShell prompts and avoid command arguments, shared chat, checked-in settings or log output. The test ratio used by the mocks is a fixture. Set the rate for the approved Sandbox exercise explicitly.

   | Variable | Value source |
   | --- | --- |
   | `NASHMI_PAYPAL_SANDBOX_CLIENT_ID` | Sandbox app Client ID |
   | `NASHMI_PAYPAL_SANDBOX_CLIENT_SECRET` | Sandbox app Client Secret |
   | `NASHMI_PAYPAL_SANDBOX_MERCHANT_ID` | The linked Sandbox business account |
   | `NASHMI_PAYPAL_SANDBOX_WEBHOOK_URL` | The registered HTTPS callback |
   | `NASHMI_PAYPAL_SANDBOX_USD_PER_JOD` | The chosen USD amount per JOD, using a decimal point |
   | `NASHMI_PAYPAL_SANDBOX_ENABLE_CHECKOUT` | Leave unset until Sandbox checkout verification is authorized |

4. When that verification is authorized, install PayPal Commerce from **Configuration → Local plugins**, then restart the Development app with the values above. Enable the Sandbox checkout opt-in in that process and activate PayPal Commerce in **Configuration → Payment methods**. Keep Check/Money Order active. Confirm that the PayPal button appears only after authenticated webhook lookup succeeds.
5. With separate authorization, use a Sandbox buyer and compare the native JOD quote, USD approval, capture response and signed webhook to the same order. After testing, deactivate PayPal and clear the process values. Any changed order or mail state should be handled as part of that test.

## Changed files

Sandbox profile, conversion, transport, checkout and webhook changes are under `Source/src/Plugins/Nop.Plugin.Payments.PayPalCommerce/`. The Debug DLL and payment-info view were staged in the existing local plugin directory. The plugin manifest and payment activation settings were left alone. No separate checkout engine or new package dependency was introduced.
