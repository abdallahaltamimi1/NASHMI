# NASHMI PayPal Sandbox

## Status

The official PayPal Commerce 5.00.7 plugin is installed in the existing nopCommerce 5.00.2 store (.NET 10). The package declares support for 5.00. The standard payment grid lists PayPal as inactive and Check / Money Order as active. The store is running at [localhost:59580](http://localhost:59580/). [Official PayPal Commerce documentation](https://docs.nopcommerce.com/en/getting-started/configure-payments/payment-methods/paypal-commerce.html) · [nopCommerce 5.00.2 release notes](https://www.nopcommerce.com/en/release-notes).

## Currency and payment validation

PayPal REST supports USD and omits JOD. This integration reuses the Phase 4.1 conversion. nopCommerce calculates the order in JOD, including discounts, shipping and tax. PayPal receives the final total in USD at the explicit Sandbox rate, rounded once to two decimal places. The plugin binds the JOD total, rate and provider order ID to the native order. Server-side checks match the amount, currency, merchant, approval state and capture before marking the order paid. [PayPal currency codes](https://developer.paypal.com/reference/currency-codes/) · [Orders v2](https://developer.paypal.com/api/orders/v2).

The plugin now requires an explicit `APPROVED` wallet order before native order placement. A local per-order lock and an existing-order check prevent repeated store order creation. The direct confirmation and signed webhook paths share a settlement lock and reload the order before updating its paid state and capture transaction ID. PayPal receives a stable capture idempotency key per provider order. The lock is scoped to the single local Nop.Web process. [PayPal request idempotency](https://developer.paypal.com/api/rest/requests/).

The native plugin ships a filter that removes its row from the standard payment grid. This installation uses that grid for Sandbox activation, so the PayPal-specific filter was removed. The existing checkout layout, branding and offline method were preserved. The production source changes are confined to the PayPal plugin's `Services/EventConsumer.cs`, `Services/NashmiUsdQuote.cs` and `Services/PayPalCommerceServiceManager.cs`.

## Test results

| Verification | Result |
| --- | --- |
| PayPal plugin Debug and Release builds | Both passed with zero warnings and errors against the existing solution outputs. |
| Mocked payment and local checks | 40 passed. Covered matching approval and capture, cancelled or incomplete approval, pending and failed captures, altered amount or currency, foreign order or merchant, duplicate capture records and stable retry keys. The tests used an in-memory HTTP handler. |
| Running store checks | 10 passed. Verified the installed plugin, the inactive PayPal and active offline method, the protected setup status, the checkout guard, native checkout and the 5 JOD cart discount. The isolated test basket was cleared. |
| Credential launcher | PowerShell syntax and occupied-port preflight passed. The authenticated branch requires the user's local credentials. |
| Database | Native install registered the plugin, its default settings and localization, and the `PayPalToken` schema. The table is empty. No PayPal credentials are stored in nopCommerce settings. Before and after snapshots match for all 60 products, four categories, stock, prices, attributes and pictures. The order count remained two. |

Evidence is under [Verification/PayPalSandbox](../Verification/PayPalSandbox). Actual PayPal OAuth, buyer approval, cancelled and failed checkout, capture replay, signed webhook delivery, order status and capture records await credential entry and Sandbox verification.

## Local credential entry

Open [PayPal Sandbox configuration](http://localhost:59580/Admin/PayPalCommerce/SandboxSetup) in the local nopCommerce dashboard. Enter the Sandbox Client ID and Client Secret in the masked fields and select **Save and verify Sandbox**. Sandbox mode is fixed on. The same page displays the real PayPal OAuth result. Neither field is filled from saved settings. To recheck previously saved credentials, leave both fields blank.

The configuration page requires administrator authentication, Manage Payment Methods permission and an antiforgery token for changes. The page accepts direct loopback requests in Development, rejects forwarded requests and disables HTTP caching and framing. Only credentials accepted by PayPal Sandbox are persisted. They are encrypted with an isolated Windows current-user DPAPI key ring in an ignored App_Data directory. The nopCommerce settings database does not store plaintext credentials. The PayPal HTTP client redacts authorization headers from its logs. [Windows DPAPI key protection](https://learn.microsoft.com/en-us/aspnet/core/security/data-protection/implementation/key-encryption-at-rest?view=aspnetcore-10.0) · [PayPal Sandbox OAuth](https://developer.paypal.com/api/rest/authentication).

To prepare checkout, expand **Optional Sandbox checkout setup**. Enter the Sandbox business Merchant ID, a PayPal-reachable HTTPS callback ending in `/Plugins/PayPalCommerce/Webhook`, and an explicit USD-per-JOD Sandbox rate. Register the exact callback for `PAYMENT.CAPTURE.COMPLETED` on the same Sandbox app. Select the checkout opt-in and save. The form verifies the app's callback subscription before saving opt-in. Activation is a separate step in [native payment methods](http://localhost:59580/Admin/Payment/Methods). Leave Check / Money Order active. [PayPal webhook setup](https://developer.paypal.com/api/rest/webhooks/).

The dashboard change passed Debug and Release builds, 48 mocked or local checks, and nine live HTTP checks. The live checks covered the admin route, role and loopback restrictions, antiforgery, non-caching, refusal of a posted live mode, credential non-reflection, incomplete checkout setup and storefront availability. Tests used simulated PayPal responses, and the test vault was isolated from the running store. [Admin form verification](../Verification/PayPalSandbox/AdminForm).

## Pending Sandbox acceptance

- Approve and complete a purchase with a Sandbox buyer. Compare the native JOD total, the rounded USD amount and the Sandbox capture ID. Check the native Paid status, order confirmation and transaction record.
- Cancel before approval and confirm the cart remains usable and no paid order or capture is recorded.
- Exercise a Sandbox failure and verify that the order remains unpaid, with clear feedback and no false confirmation.
- Retry the same approval or capture and replay its signed event. Verify one native order, one completed capture and one recorded settlement. Check the linked order and webhook history on both sides.
- After testing, deactivate PayPal in the native payment grid and close the credential-scoped host.

