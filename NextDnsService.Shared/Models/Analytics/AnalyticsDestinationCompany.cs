namespace NextDnsService.Models.Analytics;

public sealed class AnalyticsDestinationCompany<TQueries>
{
    public string? Company { get; init; }
    public required TQueries Queries { get; init; }
}
