# Implementation Roadmap

Each phase ends with a report and requires explicit approval before the next phase.

| Phase | Scope | Gate |
|---|---|---|
| 0 — Discovery | Inspect source, environment, SQL, status, themes, assets, risks. | Approved. |
| 1A — Workspace and validation | Independent workspace/source copy, .NET validation, restore/Release build, read-only SQL diagnostics, documentation and asset inventory. | Authorized and completed; see `PHASE-1A-REPORT.md`. |
| 1B — Installation | Review setup/database procedure; install and achieve first successful local startup only after approval. No database currently exists under proposed name. | Separate approval required. |
| 2 — Brand assets | Obtain/clear the logo, mockup, jersey/product references, fonts and imagery; document usage rights; prepare approved design system. | Asset and rights review. |
| 3 — Nashmi theme/home | Implement standalone theme and homepage from approved reference; bilingual/responsive behavior. No core edits unless separately approved. | Visual review. |
| 4 — Physical product design | Create 60 distinct product concepts across four collections and prepare photography/mockups and stories. Exclude digital items. | Product and rights review. |
| 5 — Catalog/store pages | Enter catalog-managed products/categories/content; build listings, detail, search and brand pages. | Catalog completeness review. |
| 6 — Commerce | Verify native accounts, cart, wishlist, checkout, shipping/payment configuration, orders, coupons/vouchers and admin workflows. | End-to-end commerce approval. |
| 7 — NASHMI AI | Build bilingual server-side catalog-grounded plugin, settings, safeguards and UI. | Provider/privacy and functional review. |
| 8 — Verification | Security, authorization/data isolation, responsive and RTL/LTR checks, commerce and AI behavior. | Defect review and acceptance. |
| 9 — Submission | Final documentation, presentation, source/package handoff. | Final approval. |

No phase implies permission to deploy, publish, create a real payment integration, or commit/push.
