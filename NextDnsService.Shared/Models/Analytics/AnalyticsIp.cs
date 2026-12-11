namespace NextDnsService.Models.Analytics;

public sealed class AnalyticsIp<TQueries>
{
    public string? Ip { get; init; }
    public AnalyticsNetwork? Network { get; init; }
    public AnalyticsGeo? Geo { get; init; }
    public bool? IsCellular { get; init; }
    public bool? IsVpn { get; init; }
    public string? Isp { get; init; }
    public string? CountryCode { get; init; }
    public string? Country { get; init; }
    public string? City { get; init; }
    public required TQueries Queries { get; init; }
}
