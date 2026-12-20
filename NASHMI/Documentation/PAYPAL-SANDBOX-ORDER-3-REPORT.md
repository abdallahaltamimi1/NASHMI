# NASHMI PayPal Sandbox order 3

The capture, order accounting, XXL inventory, signed webhook delivery and replay checks passed in the isolated Sandbox store. The original store uses Check / Money Order. The PayPal integration continues to restrict API traffic to Sandbox.

## Transaction verification

| Check | Result | Evidence |
| --- | --- | --- |
| Provider capture and conversion | PASS | Sandbox order `7VA36637NY296573D` has one final `COMPLETED` capture, `3L2455072C191735X`, for **56.42 USD**. The configured rate is 1 USD per 0.709 JOD, rounded to cents after conversion. |
| NASHMI status and amounts | PASS | Order **3** is **Processing / Paid**. It records the same capture ID and `COMPLETED`. Order subtotal 45 JOD, JORDAN5 discount 5 JOD, shipping 0 JOD and total 40 JOD. |
| Variant stock | PASS | SKU `NSH-JER-003-XXL` had one stock movement of −1 and is at 9 in the isolated store. The original store remains at 10. Both catalogs contain 60 products. Product prices and other variant quantities match across the stores. |
| Webhook | PASS | Actual `PAYMENT.CAPTURE.COMPLETED` event `WH-50601254YH190910M-4Y316303G89872631` reached the HTTPS relay and received HTTP 200. PayPal-initiated signed redeliveries also received 200. The earlier invalid-signature control received 503. |
| Duplicate capture and replay | PASS | Reissuing capture with the original idempotency key returned HTTP 201 and the order still had one capture with the original ID. Signed redelivery left the paid timestamp, order notes, coupon usage, email queue and stock unchanged. |
| Customer notifications | PASS for queueing | One customer order confirmation was queued as record 12, with zero attempts. Delivery was paused in the isolated environment. The separate customer paid-email template is disabled. Inbox delivery is unverified. |
| Payment feedback and double submission | PASS in focused tests | Arabic and English rendered the wallet and confirmation statuses. Executing the rendered JavaScript verified that concurrent creation shares one request, repeated approval and confirmation submit once, and the native terms prompt still blocks submission. |
| Repeat full buyer checkout after changes | NOT RUN | The completed buyer transaction is order 3. The later English and Arabic tests used uncaptured Sandbox quotes and an unapproved-order rejection. No new native paid order was created. |

## Measured stages

All results are wall-clock measurements. Provider calls are Sandbox only. The order-3 timeline uses persisted times, rounded to the precision of each source. Baseline and follow-up HTTP measurements are individual samples at different cache states. The reduced call count was confirmed in the application log.

| Stage | Measurement |
| --- | --- |
| Application handoff and order creation | Baseline PayPal handoff 3,860 ms. Warm post-change handoff 169 ms English and 313 ms Arabic. Post-change checkout create requests took 979–1,807 ms, including 815–1,336 ms in the actual PayPal Orders API. The first post-restart English handoff was 3,562 ms, despite a 2 ms controller action. |
| Buyer approval | The buyer popup and manual approval interval were uninstrumented for order 3. Programmatic unapproved-order validation took 1,577 ms before the change, then 504–885 ms. The actual post-change PayPal lookup was 390–822 ms. |
| Provider API samples | Direct OAuth 1,189–2,931 ms, webhook list 361–787 ms, order read 541–1,352 ms and capture read 462–976 ms. The provider capture replay took 741–1,369 ms. |
| Native placement and inventory | Order timestamp 19:42:43.492622 UTC to XXL stock-write timestamp 19:43:09.014988 UTC was **25.52 s**. The first order note followed at 19:43:09.205819 UTC, **25.71 s** after the order timestamp. |
| SQL operations | Query Store plan 24 had two runs in the hour. The last recorded execution ended at **19:43:08.947 UTC**, just before the stock write. Max duration **25.12 s**, mean **25.11 s** and mean CPU **73.5 ms**. The pair accumulated **50.01 s** of SQL memory waits. A separate inspection measured 68 ms to open the SQL connection and 3.1–3.7 ms for warmed evidence reads. |
| Initial capture and paid write | PayPal recorded capture at 19:43:11 UTC. NASHMI persisted Paid at 19:43:12.577413 UTC, about **1.58 s** after the provider timestamp and **29.09 s** after the native order timestamp. Original capture request duration was uninstrumented. |
| Webhook | Original provider event creation to listener receipt confirmation **13.13 s**, covering provider delivery and server work together. On signed redelivery, the isolated handler took **1.49 s**, including 711 ms for webhook lookup and 713 ms for signature verification. |
| Final confirmation | The pre-payment confirmation page took 2,174 ms English on first render and 432 ms Arabic. Its instrumented controller actions took 8 ms and 16 ms. The original browser's final success-page rendering time is unavailable. |

The dominant order-3 delay is attributable to local SQL Server memory waits. Native inventory adjustment first formats an admin stock-history message. That lookup loads the admin language resources in bulk when its cache is cold. Query Store recorded the `LocaleStringResource` plan finishing about 68 ms before the stock write. The same interval also contained memory waits on public localization and URL records. Neither the historical timestamps nor the warm SQL read timings represent the end-to-end speed of a fresh payment.

The PayPal wallet had separate avoidable overhead. Checkout repeatedly queried the same webhook registration, and synchronous wallet AJAX blocked repaint. The plugin now caches successful readiness checks for 30 seconds per credential and callback combination, omits the product messaging script from payment pages, and uses asynchronous wallet preparation and approval. Arabic and English payment progress is visible during these steps and during final confirmation. There is no capture retry or status polling loop in the active wallet flow. Fresh order, capture and webhook signature validation remain enforced. No SQL or nopCommerce core changes were made for the measured host-side memory issue.

## Scope and evidence

- Changed only the PayPal Commerce plugin source for runtime behavior: public controller, HTTP client, service manager, timing helper, wallet and confirmation views, and plugin stylesheet.
- Debug and Release plugin builds passed with zero warnings and errors. Forty mocked and local safety checks also passed. The updated Debug plugin was exercised in the isolated store on port 59581. The temporary isolated host and HTTPS relay are now stopped. The original store is on [port 59580](http://localhost:59580/). Timing is opt-in with `NASHMI_PAYPAL_SANDBOX_TIMINGS=1` and logs stage names and durations only.
- Evidence: [provider capture and replay](/C:/Projects/NASHMI/Verification/PayPalSandbox/EndToEnd/order3-paypal-replay-timed.log), [native order audit](/C:/Projects/NASHMI/Verification/PayPalSandbox/EndToEnd/order3-local-evidence-after-replay.log), [SQL Query Store](/C:/Projects/NASHMI/Verification/PayPalSandbox/EndToEnd/order3-query-store.log), [application timings](/C:/Projects/NASHMI/Verification/PayPalSandbox/EndToEnd/isolated-store-performance.log), [feedback test](/C:/Projects/NASHMI/Verification/PayPalSandbox/EndToEnd/payment-feedback-test.log).
- Provider reference: [PayPal Orders v2](https://developer.paypal.com/api/orders/v2/), [PayPal idempotency](https://developer.paypal.com/api/rest/requests/), [PayPal webhook verification](https://developer.paypal.com/api/rest/webhooks/rest/).
