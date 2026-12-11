namespace NextDnsService.Models.Analytics;

public sealed class AnalyticsDnssec<TQueries>
{
    public bool? Validated { get; init; }
    public required TQueries Queries { get; init; }
}
