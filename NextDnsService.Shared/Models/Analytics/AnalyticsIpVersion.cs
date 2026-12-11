namespace NextDnsService.Models.Analytics;

public sealed class AnalyticsIpVersion<TQueries>
{
    public int? Version { get; init; }
    public required TQueries Queries { get; init; }
}
