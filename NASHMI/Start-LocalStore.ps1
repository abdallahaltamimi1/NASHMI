$ErrorActionPreference = 'Stop'
Set-Location 'C:\Projects\NASHMI\Source\src'
dotnet build .\NopCommerce.sln --configuration Debug --no-restore
if ($LASTEXITCODE -ne 0) { throw 'Build failed; server was not started.' }
dotnet run --project .\Presentation\Nop.Web\Nop.Web.csproj --configuration Debug --no-build --launch-profile Nop.Web
