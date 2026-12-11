namespace NextDnsService.Models.Analytics;

public sealed class AnalyticsGeo
{
    public double? Latitude { get; init; }
    public double? Longitude { get; init; }
    public string? CountryCode { get; init; }
    public string? Country { get; init; }
    public string? City { get; init; }
}
