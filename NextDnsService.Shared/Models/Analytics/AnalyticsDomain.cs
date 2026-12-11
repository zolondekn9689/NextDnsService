namespace NextDnsService.Models.Analytics;

public sealed class AnalyticsDomain<TQueries>
{
    public string? Domain { get; init; }
    public string? Root { get; init; }
    public string? Tracker { get; init; }
    public required TQueries Queries { get; init; }
}
