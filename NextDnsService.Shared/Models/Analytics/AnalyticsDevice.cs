namespace NextDnsService.Models.Analytics;

public sealed class AnalyticsDevice<TQueries>
{
    public string? Id { get; init; }
    public string? Name { get; init; }
    public string? Model { get; init; }
    public string? LocalIp { get; init; }
    public required TQueries Queries { get; init; }
}
