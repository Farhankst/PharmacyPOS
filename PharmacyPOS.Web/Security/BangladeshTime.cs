using System.Globalization;

namespace PharmacyPOS.Web.Security;

// Bangladesh standard time for current business records, independent of server timezone.
public static class BangladeshTime
{
    public static readonly TimeSpan Offset = TimeSpan.FromHours(6);

    public static DateTime Now => DateTimeOffset.UtcNow.ToOffset(Offset).DateTime;

    public static DateTimeOffset FromUtc(DateTimeOffset instant) => instant.ToOffset(Offset);

    public static string Format(DateTime localTime) =>
        localTime.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture);

    public static DateTime StartOfDay(DateOnly date) =>
        date.ToDateTime(TimeOnly.MinValue);
}
