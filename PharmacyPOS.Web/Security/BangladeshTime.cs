using System.Globalization;

namespace PharmacyPOS.Web.Security;

// Bangladesh standard time for current business records, independent of server timezone.
public static class BangladeshTime
{
    public static readonly TimeSpan Offset = TimeSpan.FromHours(6);

    public static DateTimeOffset FromUtc(DateTimeOffset instant) => instant.ToOffset(Offset);

    public static string Format(DateTimeOffset instant) =>
        FromUtc(instant).ToString("dd MMM yyyy, hh:mm:ss tt", CultureInfo.InvariantCulture);

    public static DateTimeOffset StartOfDayUtc(DateOnly date) =>
        new DateTimeOffset(date.ToDateTime(TimeOnly.MinValue), Offset).ToUniversalTime();
}
