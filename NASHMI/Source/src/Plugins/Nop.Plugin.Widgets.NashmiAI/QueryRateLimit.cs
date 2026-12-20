using System.Net;

namespace Nop.Plugin.Widgets.NashmiAI;

public sealed class QueryRateLimit
{
    private readonly object _gate = new();
    private readonly Dictionary<IPAddress, int> _requests = new();
    private DateTimeOffset _reset;
    private int _total;

    public bool TryAcquire(IPAddress address, out int retryAfter)
    {
        lock (_gate)
        {
            var now = DateTimeOffset.UtcNow;
            if (now >= _reset)
            {
                _requests.Clear();
                _total = 0;
                _reset = now.AddMinutes(1);
            }

            address = address?.IsIPv4MappedToIPv6 == true ? address.MapToIPv4() : address ?? IPAddress.None;
            var count = _requests.GetValueOrDefault(address);
            retryAfter = (int)Math.Ceiling((_reset - now).TotalSeconds);
            if (_total >= 60 || count >= 12)
                return false;

            _requests[address] = count + 1;
            _total++;
            return true;
        }
    }
}
