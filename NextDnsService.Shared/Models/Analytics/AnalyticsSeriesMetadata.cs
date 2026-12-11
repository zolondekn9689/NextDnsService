namespace NextDnsService.Models.Analytics;

public sealed class AnalyticsSeriesMetadata
{
    public IReadOnlyList<DateTimeOffset>? Times { get; init; }
    public int? Interval { get; init; }
}
