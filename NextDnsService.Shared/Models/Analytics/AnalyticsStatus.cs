namespace NextDnsService.Models.Analytics;

public sealed class AnalyticsStatus<TQueries>
{
    public string? Status { get; init; }
    public required TQueries Queries { get; init; }
}
