namespace NextDnsService.Models.Analytics;

public sealed class AnalyticsQueryType<TQueries>
{
    public int? Type { get; init; }
    public string? Name { get; init; }
    public required TQueries Queries { get; init; }
}
