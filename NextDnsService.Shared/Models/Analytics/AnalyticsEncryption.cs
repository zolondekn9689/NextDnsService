namespace NextDnsService.Models.Analytics;

public sealed class AnalyticsEncryption<TQueries>
{
    public bool? Encrypted { get; init; }
    public required TQueries Queries { get; init; }
}
