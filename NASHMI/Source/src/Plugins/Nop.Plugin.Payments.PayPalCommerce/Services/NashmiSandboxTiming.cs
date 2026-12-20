using System.Diagnostics;

namespace Nop.Plugin.Payments.PayPalCommerce.Services;

internal sealed class NashmiSandboxTiming(string stage) : IDisposable
{
    private readonly long _started = Stopwatch.GetTimestamp();

    internal static NashmiSandboxTiming Measure(string stage) =>
        Environment.GetEnvironmentVariable("NASHMI_PAYPAL_SANDBOX_TIMINGS") == "1" ? new(stage) : null;

    public void Dispose() =>
        Console.WriteLine(FormattableString.Invariant(
            $"NASHMI PayPal Sandbox timing {stage}: {Stopwatch.GetElapsedTime(_started).TotalMilliseconds:F0} ms"));
}
