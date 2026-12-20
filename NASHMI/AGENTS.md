# NASHMI workspace instructions

These instructions apply only to this independent NASHMI workspace. SmartEvent-Marketplace and ORBIT are separate projects; do not read from, copy assets from, configure, or modify them for NASHMI.

## Scope and approvals

- Treat `Documentation/PROJECT-BRIEF.md` and the approved master specification as the NASHMI requirements source. Record later changes in `Documentation/DECISION-LOG.md`.
- Work only in `C:\Projects\NASHMI`. The original nopCommerce source at `C:\Users\user\Downloads\nopCommerce_5.00.2_Source` is read-only; implementation belongs in the copy under `Source/`.
- Phases are gated. Phase 1A is complete after its report. Do not start database installation, design/theme implementation, product creation, AI integration, deployment, or another phase until the user explicitly approves that phase.
- Never create or modify a database, run migrations, install nopCommerce, or change SQL Server configuration without the phase-specific authorization.
- Do not overwrite existing NASHMI files. Inspect paths before creating or replacing files; preserve originals and references.
- Do not commit or push without explicit approval. Do not introduce machine-wide tools or unnecessary dependencies without approval.

## Product and brand rules

- This is one store with two business-facing account types: Admin (native Administrators role) and User (native Registered role). Preserve required internal roles, including Guests. Do not add vendors, sellers, employees, or other business-facing roles.
- Use native nopCommerce catalog, stock, cart, wishlist, checkout, account, order, discount, and admin features wherever suitable. Store product data in the catalog; never hardcode production products, prices, or stock in views.
- Keep the four approved collections and minimum 15 distinct physical products in each. Variants do not count separately.
- Arabic and English storefronts must use RTL and LTR respectively. Preserve responsive behavior.
- Do not claim official national-team uniform, FIFA/AFC/federation/manufacturer affiliation, or use third-party marks/artwork without permission. Track unresolved rights in the decision log.
- 2027 and 2030 describe ambitions, not achieved results. No audio, ringtones, digital products/downloads, fifth collection, or multi-vendor functionality.
- Never expose credentials, provider keys, or personal data. Keep AI provider integration server-side and grounded in current catalog data.

## Verification and reporting

- Each phase must have an execution report and explicit approval before the next phase.
- Report commands, outcomes, warnings, errors, and blockers honestly. Never claim an unrun check passed.
- Keep core nopCommerce functionality intact; prefer theme overrides and standalone plugins over core changes.
