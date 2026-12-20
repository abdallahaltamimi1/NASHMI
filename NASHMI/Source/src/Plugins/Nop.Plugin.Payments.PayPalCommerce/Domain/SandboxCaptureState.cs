namespace Nop.Plugin.Payments.PayPalCommerce.Domain;

public enum SandboxCaptureState
{
    Unconfirmed,
    Pending,
    Failed,
    Paid
}
