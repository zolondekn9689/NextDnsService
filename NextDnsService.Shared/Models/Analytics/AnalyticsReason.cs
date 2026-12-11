namespace NextDnsService.Models.Analytics;

public sealed class AnalyticsReason<TQueries>
{
    public string? Id { get; init; }
    public string? Name { get; init; }
    public required TQueries Queries { get; init; }
}
