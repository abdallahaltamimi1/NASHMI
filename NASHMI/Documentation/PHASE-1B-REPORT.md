# Phase 1B — Local store installed

Date: 2026-12-17

- Storefront: http://localhost:59580/
- Administration: http://localhost:59580/Admin
- Administrator: admin@nashmi.local. Generated password is in `Verification/local-admin-credentials.json`, readable only by the current Windows account under its file ACL and excluded from Git.
- Restart: run `C:\Projects\NASHMI\Start-LocalStore.ps1` from PowerShell after stopping any existing instance. The server runs in the current terminal; leave it open.

## Installation and configuration

Created the dedicated NASHMI_Development SQL Server database through the standard nopCommerce installer. Windows Authentication, localhost, encryption enabled with TrustServerCertificate for local development. No existing database was reused. Installed without sample products. DefaultClean remains active. Store URL is http://localhost:59580/.

Backed up copied App_Data settings to Verification/Phase1B-backup, reset stale installation state, and changed the copied cache directory to the NASHMI workspace. Installed only manual Check/Money Order payment, fixed shipping, fixed tax, and local pickup plugins. No external payment integration or transaction was performed.

## Verification

PASS: Release solution build (`dotnet build .\NopCommerce.sln -c Release --no-restore --verbosity minimal`), zero errors and zero warnings in this incremental run. The existing CS0108 warning at Nop.Services/Connected Services/EuropaCheckVatService/Reference.cs:328 remains unchanged; it was recorded in Phase 1A. Build log: Verification/phase1b-build.log.

PASS: Local HTTP integration checks: storefront HTTP 200; anonymous Admin request redirects to login; administrator credentials authenticate and reach /Admin with dashboard markup; product list, add-product form, category list and public search return HTTP 200; authenticated ProductList JSON reports zero products. Database and configured store URL verified. No catalog products were created. Product save/edit/delete and complete checkout were not exercised.

BLOCKED: Browser visual/interaction verification. The browser origin gate initially declined localhost, then a saved permission restriction continued to block access even after explicit user approval. No alternate browser was used. The checks above are HTTP integration checks, not visual browser tests.

## Scope and outcome

Working local store is running in Development mode on localhost only. Original download, ORBIT, and SmartEvent projects were not modified. No custom theme, branding, jersey catalog, AI, production deployment, commits, or pushes. Await supplied references and explicit next-phase approval.
