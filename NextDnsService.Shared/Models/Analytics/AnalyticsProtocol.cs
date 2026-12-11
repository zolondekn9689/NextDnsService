namespace NextDnsService.Models.Analytics;

public sealed class AnalyticsProtocol<TQueries>
{
    public string? Protocol { get; init; }
    public required TQueries Queries { get; init; }
}
