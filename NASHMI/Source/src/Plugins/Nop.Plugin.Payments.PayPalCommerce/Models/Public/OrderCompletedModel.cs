namespace Nop.Plugin.Payments.PayPalCommerce.Models.Public;

using Nop.Plugin.Payments.PayPalCommerce.Domain;

/// <summary>
/// Represents the order completed model
/// </summary>
public record OrderCompletedModel : OrderModel
{
    public SandboxCaptureState CaptureState { get; set; }
}
