namespace NextDnsService.Models.Analytics;

public sealed class AnalyticsSeriesQuery
{
    public string? Interval { get; init; }
    public string? Alignment { get; init; }
    public string? Timezone { get; init; }
    public string? Partials { get; init; }
}
