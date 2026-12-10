namespace PharmacyPOS.Application.Interfaces;

// Scoped to one business operation, populated only from the authenticated server-side actor.
public sealed class BusinessAuditContext
{
    public string? UserName { get; private set; }
    public string? IpAddress { get; private set; }
    public DateTime LocalTime { get; private set; }

    public void Set(string userName, string? ipAddress, DateTime localTime)
    {
        if (string.IsNullOrWhiteSpace(userName) || userName.Length > 256)
            throw new ArgumentException("A valid audit username is required.", nameof(userName));
        if (ipAddress?.Length > 64)
            throw new ArgumentException("Invalid audit IP address.", nameof(ipAddress));
        UserName = userName;
        IpAddress = ipAddress;
        LocalTime = localTime;
    }
}
