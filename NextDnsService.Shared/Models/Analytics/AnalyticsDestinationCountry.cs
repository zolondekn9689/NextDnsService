namespace NextDnsService.Models.Analytics;

public sealed class AnalyticsDestinationCountry<TQueries>
{
    public string? Code { get; init; }
    public string? Name { get; init; }
    public IReadOnlyList<string>? Domains { get; init; }
    public required TQueries Queries { get; init; }
}
