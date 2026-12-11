using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using NextDnsService.Models.Analytics;
using NextDnsService.Services;

namespace NextDnsService.Controllers;

[ApiController]
[Route("api/profiles/{profileId}/analytics")]
[NextDnsUpstreamErrors]
public sealed class AnalyticsController(AnalyticsService service) : ControllerBase
{
    [HttpGet("status")]
    public Task<AnalyticsResponse<AnalyticsStatus<long>>> GetStatus(
        [RegularExpression("^[a-zA-Z0-9]+$")] string profileId,
        [FromQuery] AnalyticsQuery query,
        CancellationToken cancellationToken) =>
        service.GetAsync<AnalyticsStatus<long>>(profileId, "status", query, cancellationToken);

    [HttpGet("status/series")]
    public Task<AnalyticsResponse<AnalyticsStatus<IReadOnlyList<long>>>> GetStatusSeries(
        [RegularExpression("^[a-zA-Z0-9]+$")] string profileId,
        [FromQuery] AnalyticsQuery query,
        [FromQuery] AnalyticsSeriesQuery series,
        CancellationToken cancellationToken) =>
        service.GetAsync<AnalyticsStatus<IReadOnlyList<long>>>(profileId, "status", query, cancellationToken, series);

    [HttpGet("domains")]
    public Task<AnalyticsResponse<AnalyticsDomain<long>>> GetDomains(
        [RegularExpression("^[a-zA-Z0-9]+$")] string profileId,
        [FromQuery] AnalyticsQuery query,
        [FromQuery] string? status,
        [FromQuery] bool? root,
        CancellationToken cancellationToken) =>
        service.GetAsync<AnalyticsDomain<long>>(profileId, "domains", query, cancellationToken, status: status, root: root);

    [HttpGet("reasons")]
    public Task<AnalyticsResponse<AnalyticsReason<long>>> GetReasons(
        [RegularExpression("^[a-zA-Z0-9]+$")] string profileId,
        [FromQuery] AnalyticsQuery query,
        CancellationToken cancellationToken) =>
        service.GetAsync<AnalyticsReason<long>>(profileId, "reasons", query, cancellationToken);

    [HttpGet("reasons/series")]
    public Task<AnalyticsResponse<AnalyticsReason<IReadOnlyList<long>>>> GetReasonsSeries(
        [RegularExpression("^[a-zA-Z0-9]+$")] string profileId,
        [FromQuery] AnalyticsQuery query,
        [FromQuery] AnalyticsSeriesQuery series,
        CancellationToken cancellationToken) =>
        service.GetAsync<AnalyticsReason<IReadOnlyList<long>>>(profileId, "reasons", query, cancellationToken, series);

    [HttpGet("ips")]
    public Task<AnalyticsResponse<AnalyticsIp<long>>> GetIps(
        [RegularExpression("^[a-zA-Z0-9]+$")] string profileId,
        [FromQuery] AnalyticsQuery query,
        CancellationToken cancellationToken) =>
        service.GetAsync<AnalyticsIp<long>>(profileId, "ips", query, cancellationToken);

    [HttpGet("ips/series")]
    public Task<AnalyticsResponse<AnalyticsIp<IReadOnlyList<long>>>> GetIpsSeries(
        [RegularExpression("^[a-zA-Z0-9]+$")] string profileId,
        [FromQuery] AnalyticsQuery query,
        [FromQuery] AnalyticsSeriesQuery series,
        CancellationToken cancellationToken) =>
        service.GetAsync<AnalyticsIp<IReadOnlyList<long>>>(profileId, "ips", query, cancellationToken, series);

    [HttpGet("devices")]
    public Task<AnalyticsResponse<AnalyticsDevice<long>>> GetDevices(
        [RegularExpression("^[a-zA-Z0-9]+$")] string profileId,
        [FromQuery] AnalyticsQuery query,
        CancellationToken cancellationToken) =>
        service.GetAsync<AnalyticsDevice<long>>(profileId, "devices", query, cancellationToken);

    [HttpGet("devices/series")]
    public Task<AnalyticsResponse<AnalyticsDevice<IReadOnlyList<long>>>> GetDevicesSeries(
        [RegularExpression("^[a-zA-Z0-9]+$")] string profileId,
        [FromQuery] AnalyticsQuery query,
        [FromQuery] AnalyticsSeriesQuery series,
        CancellationToken cancellationToken) =>
        service.GetAsync<AnalyticsDevice<IReadOnlyList<long>>>(profileId, "devices", query, cancellationToken, series);

    [HttpGet("protocols")]
    public Task<AnalyticsResponse<AnalyticsProtocol<long>>> GetProtocols(
        [RegularExpression("^[a-zA-Z0-9]+$")] string profileId,
        [FromQuery] AnalyticsQuery query,
        CancellationToken cancellationToken) =>
        service.GetAsync<AnalyticsProtocol<long>>(profileId, "protocols", query, cancellationToken);

    [HttpGet("protocols/series")]
    public Task<AnalyticsResponse<AnalyticsProtocol<IReadOnlyList<long>>>> GetProtocolsSeries(
        [RegularExpression("^[a-zA-Z0-9]+$")] string profileId,
        [FromQuery] AnalyticsQuery query,
        [FromQuery] AnalyticsSeriesQuery series,
        CancellationToken cancellationToken) =>
        service.GetAsync<AnalyticsProtocol<IReadOnlyList<long>>>(profileId, "protocols", query, cancellationToken, series);

    [HttpGet("queryTypes")]
    public Task<AnalyticsResponse<AnalyticsQueryType<long>>> GetQueryTypes(
        [RegularExpression("^[a-zA-Z0-9]+$")] string profileId,
        [FromQuery] AnalyticsQuery query,
        CancellationToken cancellationToken) =>
        service.GetAsync<AnalyticsQueryType<long>>(profileId, "queryTypes", query, cancellationToken);

    [HttpGet("queryTypes/series")]
    public Task<AnalyticsResponse<AnalyticsQueryType<IReadOnlyList<long>>>> GetQueryTypesSeries(
        [RegularExpression("^[a-zA-Z0-9]+$")] string profileId,
        [FromQuery] AnalyticsQuery query,
        [FromQuery] AnalyticsSeriesQuery series,
        CancellationToken cancellationToken) =>
        service.GetAsync<AnalyticsQueryType<IReadOnlyList<long>>>(profileId, "queryTypes", query, cancellationToken, series);

    [HttpGet("ipVersions")]
    public Task<AnalyticsResponse<AnalyticsIpVersion<long>>> GetIpVersions(
        [RegularExpression("^[a-zA-Z0-9]+$")] string profileId,
        [FromQuery] AnalyticsQuery query,
        CancellationToken cancellationToken) =>
        service.GetAsync<AnalyticsIpVersion<long>>(profileId, "ipVersions", query, cancellationToken);

    [HttpGet("ipVersions/series")]
    public Task<AnalyticsResponse<AnalyticsIpVersion<IReadOnlyList<long>>>> GetIpVersionsSeries(
        [RegularExpression("^[a-zA-Z0-9]+$")] string profileId,
        [FromQuery] AnalyticsQuery query,
        [FromQuery] AnalyticsSeriesQuery series,
        CancellationToken cancellationToken) =>
        service.GetAsync<AnalyticsIpVersion<IReadOnlyList<long>>>(profileId, "ipVersions", query, cancellationToken, series);

    [HttpGet("dnssec")]
    public Task<AnalyticsResponse<AnalyticsDnssec<long>>> GetDnssec(
        [RegularExpression("^[a-zA-Z0-9]+$")] string profileId,
        [FromQuery] AnalyticsQuery query,
        CancellationToken cancellationToken) =>
        service.GetAsync<AnalyticsDnssec<long>>(profileId, "dnssec", query, cancellationToken);

    [HttpGet("dnssec/series")]
    public Task<AnalyticsResponse<AnalyticsDnssec<IReadOnlyList<long>>>> GetDnssecSeries(
        [RegularExpression("^[a-zA-Z0-9]+$")] string profileId,
        [FromQuery] AnalyticsQuery query,
        [FromQuery] AnalyticsSeriesQuery series,
        CancellationToken cancellationToken) =>
        service.GetAsync<AnalyticsDnssec<IReadOnlyList<long>>>(profileId, "dnssec", query, cancellationToken, series);

    [HttpGet("encryption")]
    public Task<AnalyticsResponse<AnalyticsEncryption<long>>> GetEncryption(
        [RegularExpression("^[a-zA-Z0-9]+$")] string profileId,
        [FromQuery] AnalyticsQuery query,
        CancellationToken cancellationToken) =>
        service.GetAsync<AnalyticsEncryption<long>>(profileId, "encryption", query, cancellationToken);

    [HttpGet("encryption/series")]
    public Task<AnalyticsResponse<AnalyticsEncryption<IReadOnlyList<long>>>> GetEncryptionSeries(
        [RegularExpression("^[a-zA-Z0-9]+$")] string profileId,
        [FromQuery] AnalyticsQuery query,
        [FromQuery] AnalyticsSeriesQuery series,
        CancellationToken cancellationToken) =>
        service.GetAsync<AnalyticsEncryption<IReadOnlyList<long>>>(profileId, "encryption", query, cancellationToken, series);

    [HttpGet("destinations/countries")]
    public Task<AnalyticsResponse<AnalyticsDestinationCountry<long>>> GetDestinationsCountries(
        [RegularExpression("^[a-zA-Z0-9]+$")] string profileId,
        [FromQuery] AnalyticsQuery query,
        CancellationToken cancellationToken) =>
        service.GetAsync<AnalyticsDestinationCountry<long>>(profileId, "destinations", query, cancellationToken, destinationType: "countries");

    [HttpGet("destinations/countries/series")]
    public Task<AnalyticsResponse<AnalyticsDestinationCountry<IReadOnlyList<long>>>> GetDestinationsCountriesSeries(
        [RegularExpression("^[a-zA-Z0-9]+$")] string profileId,
        [FromQuery] AnalyticsQuery query,
        [FromQuery] AnalyticsSeriesQuery series,
        CancellationToken cancellationToken) =>
        service.GetAsync<AnalyticsDestinationCountry<IReadOnlyList<long>>>(profileId, "destinations", query, cancellationToken, series, destinationType: "countries");

    [HttpGet("destinations/companies")]
    public Task<AnalyticsResponse<AnalyticsDestinationCompany<long>>> GetDestinationsCompanies(
        [RegularExpression("^[a-zA-Z0-9]+$")] string profileId,
        [FromQuery] AnalyticsQuery query,
        CancellationToken cancellationToken) =>
        service.GetAsync<AnalyticsDestinationCompany<long>>(profileId, "destinations", query, cancellationToken, destinationType: "gafam");

    [HttpGet("destinations/companies/series")]
    public Task<AnalyticsResponse<AnalyticsDestinationCompany<IReadOnlyList<long>>>> GetDestinationsCompaniesSeries(
        [RegularExpression("^[a-zA-Z0-9]+$")] string profileId,
        [FromQuery] AnalyticsQuery query,
        [FromQuery] AnalyticsSeriesQuery series,
        CancellationToken cancellationToken) =>
        service.GetAsync<AnalyticsDestinationCompany<IReadOnlyList<long>>>(profileId, "destinations", query, cancellationToken, series, destinationType: "gafam");
}
