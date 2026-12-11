using System.ComponentModel.DataAnnotations;

namespace NextDnsService.Models.Analytics;

public sealed class AnalyticsQuery
{
    public string? From { get; init; }
    public string? To { get; init; }
    public string? Device { get; init; }
    public string? Cursor { get; init; }

    [Range(1, 500)]
    public int? Limit { get; init; }
}
