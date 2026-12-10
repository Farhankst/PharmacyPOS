using Microsoft.AspNetCore.Components.Server.Circuits;

namespace PharmacyPOS.Web.Security;

// Capture the server-observed IP during circuit establishment/reconnection,
// not from browser-supplied headers or a stale HttpContext during later UI events.
public sealed class CircuitConnectionInfo
{
    public string? IpAddress { get; internal set; }
}

public sealed class AuditCircuitHandler(CircuitConnectionInfo info, IHttpContextAccessor http) : CircuitHandler
{
    public override Task OnConnectionUpAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        info.IpAddress = http.HttpContext?.Connection.RemoteIpAddress?.ToString();
        return Task.CompletedTask;
    }
}
