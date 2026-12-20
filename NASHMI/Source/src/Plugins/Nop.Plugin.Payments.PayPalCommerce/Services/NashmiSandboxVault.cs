using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;

namespace Nop.Plugin.Payments.PayPalCommerce.Services;

internal sealed class NashmiSandboxCredentials
{
    public string ClientId { get; init; }
    public string ClientSecret { get; init; }
    public string MerchantId { get; init; }
    public string WebhookUrl { get; init; }
    public string UsdPerJod { get; init; }
    public bool EnableCheckout { get; init; }
}

internal sealed class NashmiSandboxVault
{
    private readonly DirectoryInfo _directory;
    private readonly Lazy<IDataProtector> _protector;

    internal NashmiSandboxVault(string contentRoot)
    {
        _directory = new(Path.Combine(contentRoot, "App_Data", "DataProtectionKeys", "NashmiPayPalSandbox"));
        _protector = new(() => DataProtectionProvider.Create(_directory, builder =>
        {
            if (!OperatingSystem.IsWindows())
                throw new PlatformNotSupportedException("The local PayPal Sandbox vault uses Windows DPAPI.");
            builder.SetApplicationName("NASHMI.PayPal.Sandbox").ProtectKeysWithDpapi();
        })
            .CreateProtector("NASHMI.PayPal.Sandbox.Credentials.v1"));
    }

    internal bool TryRead(out NashmiSandboxCredentials credentials)
    {
        credentials = null;
        try
        {
            var encrypted = File.ReadAllText(Path.Combine(_directory.FullName, "sandbox.protected"));
            credentials = JsonSerializer.Deserialize<NashmiSandboxCredentials>(_protector.Value.Unprotect(encrypted));
            return credentials != null;
        }
        catch (Exception exception) when (exception is FileNotFoundException or DirectoryNotFoundException)
        {
            return true;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or
            CryptographicException or JsonException or InvalidOperationException)
        {
            return false;
        }
    }

    internal void Save(NashmiSandboxCredentials credentials)
    {
        _directory.Create();
        var encrypted = _protector.Value.Protect(JsonSerializer.Serialize(credentials));
        var staging = Path.Combine(_directory.FullName, $"{Guid.NewGuid():N}.tmp");
        try
        {
            File.WriteAllText(staging, encrypted);
            File.Move(staging, Path.Combine(_directory.FullName, "sandbox.protected"), overwrite: true);
        }
        finally
        {
            File.Delete(staging);
        }
    }
}
