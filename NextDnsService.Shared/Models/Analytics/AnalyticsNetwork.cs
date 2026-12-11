namespace NextDnsService.Models.Analytics;

public sealed class AnalyticsNetwork
{
    public bool? Cellular { get; init; }
    public bool? Vpn { get; init; }
    public string? Isp { get; init; }
    public long? Asn { get; init; }
}
