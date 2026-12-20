# Visual Studio startup

Open `C:\Projects\NASHMI\Source\src\NopCommerce.sln`.
Select **Debug | Any CPU**, startup project **Nop.Web**, launch profile **Nop.Web** (Kestrel), then F5 or Ctrl+F5.

- Storefront: http://localhost:59580/
- Administration: http://localhost:59580/Admin
- Existing credentials: Verification/local-admin-credentials.json (unchanged).
- SQL: localhost / NASHMI_Development / Windows Authentication.

The prior Visual Studio window was using the original Downloads solution, whose HTTPS-first profile launched 59579. The NASHMI profile now has only HTTP 59580 and an explicit storefront launch URL. Visual Studio was switched to the workspace solution, with Nop.Web selected as the single startup project. IIS Express has no active project profile; its unused default site was left alone.

Save edits under C:\Projects\NASHMI\Source. Razor runtime compilation is enabled by nopCommerce. C# changes require rebuilding/restarting; save and run from Visual Studio. New themes must also be selected in store settings after implementation. After switching Debug/Release, or changing plugin source, Build Solution (Ctrl+Shift+B) before starting: nopCommerce shares plugin output directories between configurations. Start-LocalStore.ps1 now builds the whole solution in Debug before launching the same Nop.Web profile.

Checks: actual Visual Studio Ctrl+F5 started the workspace Debug executable on 59580 only; storefront, existing administrator authentication, dashboard, and catalog HTTP checks passed. F5 initially exposed Release plugin DLLs; rebuilt the solution in Debug rather than suppressing the debugger warning. No authentication/core/admin logic was changed and no database was recreated.

Final verification: F5 successfully attached the debugger to C:\Projects\NASHMI\Source\src\Presentation\Nop.Web\bin\Debug\net10.0\Nop.Web.exe. Only port 59580 was listening; storefront returned 200 and existing administrator authentication reached /Admin with dashboard markup. Visual Studio toolbar confirmed Nop.Web for both startup project and launch profile. Debug solution build succeeded with zero errors and the existing CS0108 warning. No debugger settings were changed to suppress warnings.

Browser auto-launch is enabled with explicit http://localhost:59580/ in the profile. Browser address-bar/visual rendering verification was not completed because browser automation access was restricted. Storefront/dashboard verification used local HTTP requests. A browser may retain an old 59579 tab; use the new HTTP URL above.
