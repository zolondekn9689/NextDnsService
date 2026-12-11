namespace NextDnsService.Models.Analytics;

public sealed class AnalyticsResponse<TRow>
{
    public required IReadOnlyList<TRow> Data { get; init; }
    public AnalyticsMetadata? Meta { get; init; }
}
