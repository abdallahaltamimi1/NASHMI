#Requires -Version 7.2
[CmdletBinding()]
param([switch]$StartCheckout)

$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'
$sandbox = 'https://api-m.sandbox.paypal.com'
$storeUrl = 'http://localhost:59580'
$webRoot = Join-Path $PSScriptRoot 'Source/src/Presentation/Nop.Web'
$app = Join-Path $webRoot 'bin/Debug/net10.0/Nop.Web.dll'

if ($StartCheckout) {
    if (!(Test-Path -LiteralPath $app -PathType Leaf)) {
        throw 'Build Nop.Web in Debug before launching the Sandbox store.'
    }
    if (Get-NetTCPConnection -LocalPort 59580 -State Listen -ErrorAction SilentlyContinue) {
        throw 'Close the NASHMI host on port 59580 before starting the credential-scoped host.'
    }
    $merchant = (Read-Host 'Sandbox business account Merchant ID').Trim()
    $callback = (Read-Host 'Registered Sandbox HTTPS webhook URL').Trim()
    $rateText = (Read-Host 'USD per 1 JOD for the Sandbox exercise').Trim()
    $rate = [decimal]0
    if (!$merchant -or
        ![decimal]::TryParse($rateText, [Globalization.NumberStyles]::AllowDecimalPoint,
            [Globalization.CultureInfo]::InvariantCulture, [ref]$rate) -or $rate -le 0 -or $rate -gt 10) {
        throw 'Enter the Sandbox Merchant ID and an explicit positive USD-per-JOD rate with a decimal point.'
    }
    $uri = $null
    if (![uri]::TryCreate($callback, [UriKind]::Absolute, [ref]$uri) -or
        $uri.Scheme -ne 'https' -or $uri.IsLoopback -or $uri.UserInfo -or $uri.Query -or $uri.Fragment -or
        !$uri.AbsolutePath.EndsWith('/Plugins/PayPalCommerce/Webhook', [StringComparison]::OrdinalIgnoreCase)) {
        throw 'Enter a PayPal-reachable HTTPS callback ending in /Plugins/PayPalCommerce/Webhook.'
    }
}

$clientId = (Read-Host 'PayPal Sandbox Client ID' -MaskInput).Trim()
$secret = Read-Host 'PayPal Sandbox Client Secret' -AsSecureString
if (!$clientId -or $secret.Length -eq 0) {
    throw 'Both Sandbox app credentials are required.'
}

try {
    $credential = [pscredential]::new($clientId, $secret)
    $request = @{
        Uri = "$sandbox/v1/oauth2/token"
        Method = 'Post'
        Authentication = 'Basic'
        Credential = $credential
        ContentType = 'application/x-www-form-urlencoded'
        Body = @{grant_type='client_credentials'}
        MaximumRedirection = 0
        TimeoutSec = 20
        SkipHttpErrorCheck = $true
        Verbose = $false
        Debug = $false
    }
    $oauth = Invoke-WebRequest @request
} catch {
    throw 'Could not reach the PayPal Sandbox OAuth service. Check the local network and try again.'
}
if ($oauth.StatusCode -ne 200) {
    throw "PayPal Sandbox OAuth returned HTTP $($oauth.StatusCode). Confirm that both values belong to the same Sandbox app."
}
try {
    $token = ($oauth.Content | ConvertFrom-Json).access_token
} catch {
    throw 'PayPal Sandbox OAuth returned an unreadable response.'
}
if (!$token) { throw 'PayPal Sandbox OAuth did not issue a token.' }
Write-Host 'PayPal Sandbox OAuth succeeded.'
if (!$StartCheckout) { return }

try {
    $request = @{
        Uri = "$sandbox/v1/notifications/webhooks"
        Authentication = 'Bearer'
        Token = (ConvertTo-SecureString $token -AsPlainText -Force)
        MaximumRedirection = 0
        TimeoutSec = 20
        Verbose = $false
        Debug = $false
    }
    $response = Invoke-RestMethod @request
} catch {
    throw 'The Sandbox app webhook lookup failed. Check the PayPal app registration.'
}
$matching = @($response.webhooks | Where-Object {
    $_.id -and $_.url -ceq $callback -and
    ($_.event_types.name -contains 'PAYMENT.CAPTURE.COMPLETED' -or $_.event_types.name -contains '*')
})
if ($matching.Count -ne 1) {
    throw 'Register the exact callback URL for Payment capture completed on this Sandbox app.'
}

$start = [Diagnostics.ProcessStartInfo]::new()
$start.FileName = (Get-Command dotnet -CommandType Application).Source
$start.WorkingDirectory = $webRoot
$start.UseShellExecute = $false
foreach ($argument in @('exec', $app, '--urls', $storeUrl)) {
    $start.ArgumentList.Add($argument)
}
$start.Environment['DOTNET_ENVIRONMENT'] = 'Development'
$start.Environment['ASPNETCORE_ENVIRONMENT'] = 'Development'
$start.Environment['NASHMI_PAYPAL_SANDBOX_CLIENT_ID'] = $clientId
$start.Environment['NASHMI_PAYPAL_SANDBOX_CLIENT_SECRET'] = $credential.GetNetworkCredential().Password
$start.Environment['NASHMI_PAYPAL_SANDBOX_MERCHANT_ID'] = $merchant
$start.Environment['NASHMI_PAYPAL_SANDBOX_WEBHOOK_URL'] = $callback
$start.Environment['NASHMI_PAYPAL_SANDBOX_USD_PER_JOD'] = $rate.ToString([Globalization.CultureInfo]::InvariantCulture)
$start.Environment['NASHMI_PAYPAL_SANDBOX_ENABLE_CHECKOUT'] = 'true'

try {
    Write-Host "Starting the configured Sandbox host at $storeUrl."
    $process = [Diagnostics.Process]::Start($start)
} finally {
    $null = $start.Environment.Remove('NASHMI_PAYPAL_SANDBOX_CLIENT_SECRET')
}
try {
    $process.WaitForExit()
    if ($process.ExitCode -ne 0) { throw "Nop.Web exited with code $($process.ExitCode)." }
} finally {
    $process.Dispose()
}
