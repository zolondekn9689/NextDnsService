namespace NextDnsService.Models.Analytics;

public sealed class AnalyticsMetadata
{
    public AnalyticsPagination? Pagination { get; init; }
    public AnalyticsSeriesMetadata? Series { get; init; }
}
