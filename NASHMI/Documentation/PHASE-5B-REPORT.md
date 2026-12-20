# Phase 5B — NASHMI AI backend

## Implementation

`Nop.Plugin.Widgets.NashmiAI` is a standalone nopCommerce 5.00.2 widget plugin targeting .NET 10. The only source change outside the plugin directory is its project entry in `Source/src/NopCommerce.sln`. It has no storefront widget zones in this phase.

| Source under `Source/src/Plugins/Nop.Plugin.Widgets.NashmiAI/` | Responsibility |
| --- | --- |
| `Nop.Plugin.Widgets.NashmiAI.csproj`, `plugin.json`, `NashmiAiPlugin.cs` | Build output, native plugin discovery, configuration link and settings lifecycle |
| `NashmiAiStartup.cs`, `AssistantModels.cs`, `OllamaProductRanker.cs` | Provider contract, loopback HTTP client, structured ID ranking and fallback status |
| `CatalogReader.cs`, `VoucherReader.cs` | Published catalog, native unit prices and discounts, inventory and cart-aware voucher validation |
| `Controllers/AssistantController.cs`, `QueryRateLimit.cs` | Bilingual query endpoint, input checks, access filters and request limits |
| `Controllers/NashmiAiController.cs`, `Views/Configure.cshtml` | Protected native administration for enablement and local model selection |

- `POST /nashmi-ai/query` accepts JSON with the native storefront antiforgery cookie and `RequestVerificationToken` header. It accepts `query`, `language` (`en` or `ar`), `categoryId`, up to four `productIds`, `size`, `maxBudgetJod`, `couponCode`, and `useAi`. Fields can be combined. Explicit product IDs are returned in requested order. Budget searches use the current effective JOD unit price. A voucher-only request reads the shopper’s current cart and reports eligibility without applying the code.
- `GET/POST /Admin/NashmiAI/Configure` uses native admin authentication, the Manage Widgets permission and POST antiforgery validation. The plugin installs disabled. An administrator can enable it and choose an installed local model.
- Catalog and cart services supply names, public product URLs, size combinations, stock checks, unit prices and unit discounts. The voucher reader checks the store’s marked public campaigns through native discount validation and confirms current cart category or product assignments. The cart remains the source of final order and shipping totals.

## Security and limits

- Ollama receives the shopper’s query and candidate IDs, names and category labels. The plugin sends no account, cart, order, pricing, stock or voucher records to the model. The client uses only `127.0.0.1:11434` with proxies and redirects disabled and checks the local model registry before ranking.
- The model can return only a validated ordering of candidate IDs. The API discards empty, duplicate, malformed and out-of-set rankings. It uses deterministic catalog results when ranking is skipped, busy, unavailable, timed out or invalid. The HTTP response is marked non-cacheable.
- Requests are bounded to 4 KiB and 12 requests per IP or 60 total per process per minute. A single inference can run at a time. Registry lookup and inference have separate 3-second and 25-second deadlines. The endpoint respects store availability, price-display and catalog access rules. Exact stock counts follow product display settings.
- Search targets the current 60-item catalog. The backend scans at most 120 visible products, ranks up to eight candidates and returns at most four. Size quoting handles the current single-size selector and skips products that need additional configuration. Voucher prechecks apply to marked NASHMI campaigns and do not reserve stock or calculate final order totals. Rate limits reset on process restart and assume a single store process.
- Native application logging and Ollama are both local. A future storefront UI should treat the API output as data, keep user text out of logs and avoid sending personal information in the shopping prompt.
- The earlier Arabic, mobile and animation visual limitations remain recorded in [the Phase 3.2 report](PHASE-3.2-REPORT.md). Phase 5B verifies Arabic and English backend responses. No storefront chat interface or browser acceptance is part of this phase.

## Native administration and database

Installed one `Widgets.NashmiAI` 5.00.1 entry using native Local plugins administration and restarted the existing Nop.Web process. The plugin saves two native settings for enablement and the model. It creates no tables and supplies no migrations. The installed manifest retains the previous plugin entries.

The pre- and post-change SQL snapshots of NASHMI_Development are byte-identical for all 60 products, four categories, 45 product-attribute mappings, 315 attribute combinations, warehouse inventory rows, pictures and product-picture mappings. The order count stayed at two. Test cart changes used an isolated guest session and were cleaned up. No order or payment was submitted in this phase.

## Verification evidence

| Check | Result |
| --- | --- |
| .NET SDK and target | SDK 10.0.404, target net10.0, running nopCommerce 5.00.2 |
| Release and Debug solution builds | Passed with zero warnings and zero errors |
| Native storefront and administration regression | 242 checks passed across the bilingual catalog, size selections, public product routes, cart, wishlist, and existing administrator access |
| Native voucher eligibility | JORDAN5 returned its 5 JOD promotion in the eligible cart. JERSEY15 rejected the accessory-only cart and was eligible after adding a jersey. WELCOME10 rejected the guest. An unknown code was unavailable. The one-code rule blocked a second coupon. |
| Grounded pricing | The 45 JOD white Kelme jersey returned ten units for size M, in agreement with the native size endpoint. Applying JERSEY15 in the native cart changed its effective price to 38.25 JOD with a 6.75 JOD unit discount. The budget filter used the reduced price. |
| Simulated provider regressions | 12 passed, including invalid IDs, duplicate IDs, malformed output, timeout, service failure, cloud and remote model rejection, and per-IP and global quotas |

Scripts, build logs, SQL snapshots and response samples are in [Verification/Phase5B](../Verification/Phase5B). The application endpoint supplies the documented rates and status codes. The storefront design and existing checkout configuration were outside the implementation scope.

## Rollback

Disable the backend in [NASHMI AI configuration](http://localhost:59580/Admin/NashmiAI/Configure) to stop queries immediately. To remove the plugin, uninstall NASHMI AI through the [native Local plugins page](http://localhost:59580/Admin/Plugin/List) and apply the change. Native uninstall clears the plugin settings. To remove the source after uninstalling, remove its solution entry, plugin project and generated widget output.

## Ollama runtime verification

The initial live test reached the existing Ollama 0.40.23 service, but `gemma3:4b` failed with an Ollama HTTP 500 caused by the installed GPU toolchain. The endpoint returned grounded catalog data on each of those attempts. A direct CPU probe succeeded, so the plugin now requests zero GPU layers per call. This changes neither the Ollama service configuration nor the system runtime.

Provider time is elapsed wall time for the local model check and ranking call. Model load time is Ollama's reported load duration. HTTP round trip also includes the native catalog reads and serialization.

The local administrator setting now uses `qwen2.5:0.5b` on CPU. Three real storefront queries returned validated rankings from the running Ollama service.

| Query | Provider | Model load | HTTP round trip |
| --- | ---: | ---: | ---: |
| English, white Kelme jerseys | 1676 ms | 4 ms | 1781 ms |
| Arabic, white Kelme jersey | 6200 ms | 2 ms | 6262 ms |
| English, black and gold jersey | 1118 ms | 2 ms | 1190 ms |

Gemma 3 on CPU ranked the two English requests in 6,693 ms and 8,228 ms. Its Arabic request hit the 25-second deadline and returned deterministic results. Qwen finished all three requests faster. Its English black-and-gold query included the matching jersey but ranked the white one first, so exact product comparisons and filters are more reliable than free-text ordering for precise matches. The timings are three local samples. The plugin uses the documented chat and structured-output interfaces. [Ollama chat API](https://docs.ollama.com/api/chat) · [Ollama structured outputs](https://docs.ollama.com/capabilities/structured-outputs).

The final HTTP pass covered 18 admin, catalog and input checks. The live rate-limit probe returned HTTP 429 with a bounded Retry-After header. The voucher suite passed 12 checks. The Release build used four MSBuild workers. The final Debug build ran serially after a parallel retry hit an existing copy/cleanup race in unrelated nopCommerce plugins. Both final builds had zero warnings and zero errors.

The local backend is available at [the storefront](http://localhost:59580/) and configurable from [NASHMI AI settings](http://localhost:59580/Admin/NashmiAI/Configure). Storefront chat design and browser acceptance require a separately approved phase.
