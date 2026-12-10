namespace PharmacyPOS.Web.Components.Shared;

public static class PaginationDefaults
{
    public const int DefaultSize = 25;
    public static IReadOnlyList<int> Sizes { get; } = Array.AsReadOnly(new[] { 10, 25, 50, 100 });
    public static int NormalizeSize(int? size) =>
        size.HasValue && Sizes.Contains(size.Value) ? size.Value : DefaultSize;
    public static int PageCount(int total, int size) =>
        Math.Max(1, (int)Math.Ceiling(Math.Max(0, total) / (double)NormalizeSize(size)));
}
