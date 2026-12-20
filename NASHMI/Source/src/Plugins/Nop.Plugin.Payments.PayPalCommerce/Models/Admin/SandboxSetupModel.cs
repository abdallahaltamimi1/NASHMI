namespace Nop.Plugin.Payments.PayPalCommerce.Models.Admin;

public sealed record SandboxSetupModel(
    bool HasCredentials,
    string MerchantId,
    string WebhookUrl,
    string UsdPerJod,
    bool EnableCheckout,
    bool Verified,
    string Error);
