# NASHMI PayPal Sandbox acceptance

The successful end-to-end buyer checkout passed with order 3 in the isolated `NASHMI_PayPalSandbox` database. The isolated environment paused email delivery so notification records could be checked locally. The integration is complete and active in the main development store. See [the order 3 verification and performance report](PAYPAL-SANDBOX-ORDER-3-REPORT.md).

| Check | Status | Evidence |
| --- | --- | --- |
| Protected credential retrieval | PASS | A separate process reopened the Windows DPAPI vault. Actual PayPal Sandbox OAuth accepted the credentials. |
| Public HTTPS callback and app registration | PASS | TLS verification succeeded. The route-only relay blocked administration (404) and refused unsigned requests (400). The actual Sandbox app accepted and returned its capture-completed subscription. |
| Invalid webhook signature | PASS | A synthetic invalid-signature POST reached the public HTTPS listener, which returned 503 without recording a payment. |
| Isolated checkout and native payment methods | PASS | Both PayPal Sandbox and Check / Money Order were offered in the cloned checkout. The original store still has zero PayPal orders. |
| Real native English and Arabic quotes and amount validation | PASS | The store created Sandbox orders 0F3626704P898593D (English) and 9TP892074T9338235 (Arabic RTL). The actual Orders API returned PAYER_ACTION_REQUIRED and 56.42 USD for both 40.000 JOD carts despite the submitted 0.01 EUR amount. |
| Provider-only rate probe | PASS | Actual Sandbox order 7CB575813R976972X returned 56.42 USD and PAYER_ACTION_REQUIRED. All recorded Sandbox quotes remain uncaptured. |
| Actual successful and duplicate capture | PASS | Order 3 captured 56.42 USD. Repeating the capture with its original idempotency key preserved a single capture. |
| Actual buyer cancellation and payment failure | NOT RUN | The newer unapproved-order check and earlier mocked scenarios are independent of a buyer cancellation or a failed capture. |
| Paid state, capture record, stock, queued notification and signed replay | PASS | Order 3 is Processing / Paid. Red XXL stock fell from 10 to 9 once, one customer confirmation was queued, and signed redelivery was acknowledged without duplicate side effects. |

The isolated rate is 1 / 0.709 USD per JOD, stored as a decimal at setup. nopCommerce calculates the final JOD total after discounts and shipping, then the plugin rounds the USD quote once to cents. The plugin validates the stored quote against the provider capture before settlement. This test uses the central parity as its configured rate. [Central Bank of Jordan](https://cbj.gov.jo/EN/Pages/Overview_of_the_Central_Bank_of_Jordan) · [PayPal currencies](https://developer.paypal.com/reference/currency-codes/).

The webhook handler was updated for signed capture events that carry the PayPal order ID in supplementary data. It retrieves the order directly from Sandbox, resolves the native checkout reference and matches the provider order ID against the stored binding. The isolated plugin build passed with zero warnings and errors. [PayPal webhook integration](https://developer.paypal.com/api/rest/webhooks/rest/).

The public HTTPS relay forwards only the capture route and signature headers to the isolated instance. It never forwards storefront or admin traffic. The Cloudflare client is a checksum-verified portable executable in the ignored verification folder. The callback is temporary. [Cloudflare Quick Tunnels](https://developers.cloudflare.com/tunnel/get-started/quick-tunnels/).

## Main store activation

The approved PayPal build and payment progress updates are installed on [the main NASHMI store](http://localhost:59580/). Native checkout enables PayPal Sandbox and Check / Money Order. The verified app credentials remain in the Windows-protected vault. The Sandbox capture subscription now uses a temporary HTTPS relay that forwards only the capture route to port 59580. Registration, route forwarding and unsigned-request rejection passed. The public admin route returned 404.

The storefront and payment page returned HTTP 200, and the updated wallet controls rendered. Database digests matched for all products, variants, warehouse inventory, orders and 456 existing customer rows. The HTTP checks created two ordinary anonymous guest records. The main store had zero PayPal orders at activation. The isolated store and its test order remained separate. No new payment was submitted. The relay and tunnel must stay running for webhook delivery. A new Quick Tunnel hostname requires updating the Sandbox callback. [PayPal webhook verification](https://developer.paypal.com/api/rest/webhooks/rest/) · [Cloudflare Quick Tunnels](https://developers.cloudflare.com/tunnel/get-started/quick-tunnels/).

## Current configuration

The Sandbox wallet flow now shows native order review before opening PayPal. PayPal approval triggers native order placement and capture automatically. The success page requires the matching capture to be recorded as Paid. Pending and uncertain payments display a status and link to the order when available. A verified terminal decline uses native cancellation and returns stock. Check / Money Order still uses its native confirmation flow. Focused verification covered review and wallet rendering in the local store and mocked capture and callback states. No new PayPal payment was submitted.

| Setting | Value |
| --- | --- |
| Store | `http://localhost:59580/` |
| Database | `NASHMI_Development` on local SQL Server using Windows Authentication |
| Active payment methods | PayPal Commerce in Sandbox mode and Check / Money Order |
| Live payments | Disabled |
| PayPal app | NASHMI, Merchant type, Sandbox |
| Currencies | NASHMI records orders in JOD. PayPal captures USD using the configured Sandbox rate of approximately 1.4104372355 USD per JOD. |
| Webhook event | `PAYMENT.CAPTURE.COMPLETED` |
| Webhook routing | Temporary HTTPS tunnel → route-only relay on `127.0.0.1:59582` → main store on port `59580` |
| Credentials | Stored in the local Windows-protected vault. Use the same Windows account for the store and restart. |

## Restart the HTTPS webhook after reboot

1. Open `C:\Projects\NASHMI\Source\src\NopCommerce.sln` in Visual Studio. Start the **Nop.Web** launch profile so the main store is available on port 59580. [Main storefront](http://localhost:59580/) · [Visual Studio startup](STARTUP.md).
2. Open PowerShell 7 and run the existing relay launcher. It starts the route-only relay and Cloudflare Quick Tunnel in the background, then writes the new callback to `Verification\PayPalSandbox\EndToEnd\main-activation\callback.txt`. The launcher takes no PayPal credentials.

   ```powershell
   Set-Location 'C:\Projects\NASHMI'
   .\Verification\PayPalSandbox\EndToEnd\start-main-sandbox-relay.ps1
   ```

3. Open `callback.txt` locally and copy the full URL, including its private path. In the PayPal Developer dashboard, select **Sandbox → Apps & Credentials → NASHMI**. Under **Webhooks**, edit the existing capture webhook and replace its URL with the new one. Keep **Payment capture completed** selected and save. [PayPal Sandbox apps](https://developer.paypal.com/dashboard/applications/sandbox) · [PayPal webhook setup](https://developer.paypal.com/api/rest/webhooks/rest/).
4. Open the local **PayPal Sandbox configuration** page as a NASHMI administrator. Under **Optional Sandbox checkout setup**, enter that same URL in **Registered HTTPS webhook URL**. Leave the Client ID and Client Secret fields blank to reuse the saved credentials. Keep the existing Merchant ID, USD-per-JOD rate and **Allow Sandbox checkout after webhook verification** checked. Select **Save and verify Sandbox**. [Local PayPal Sandbox configuration](http://localhost:59580/Admin/PayPalCommerce/SandboxSetup).

The public URL changes each time the Quick Tunnel starts. Repeat the callback updates in both dashboards after each restart and keep the relay and tunnel running during manual checkout. Keep the callback file local. [Cloudflare Quick Tunnels](https://developers.cloudflare.com/tunnel/get-started/quick-tunnels/).

## Browser handoff

The steps below describe the earlier isolated test. Use [port 59580](http://localhost:59580/) for the approved main-store Sandbox checkout.

1. In the [isolated NASHMI store](http://127.0.0.1:59581/register), create a dedicated test customer with an address ending in `@example.test` and a password chosen in the browser. The main NASHMI store runs separately on port 59580.
2. Add the [white Kelme jersey](http://127.0.0.1:59581/nsh-jer-001-kelme-white-jersey), size M, and apply `JORDAN5` in the cart.
3. Enter synthetic billing and shipping details, select PayPal Commerce and open the PayPal popup. Sign in with a **PayPal Sandbox personal buyer** that is separate from the merchant. The PayPal approval page should be on `www.sandbox.paypal.com`.
4. Approve the Sandbox payment and complete NASHMI's confirmation. Share only the NASHMI order number or the message shown after confirmation. Do not share sign-in details.
