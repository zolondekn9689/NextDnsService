using System.Globalization;
using System.Net.Http.Json;
using NextDnsService.Models;
using NextDnsService.Models.Analytics;
using NextDnsService.Models.Blocklists;
using NextDnsService.Models.DomainLists;
using NextDnsService.Models.ParentalControl;

namespace NextDnsService.Client;

/// <summary>Calls a NextDnsService instance using a caller-owned HTTP client.</summary>
public sealed class NextDnsClient
{
    private const string ProfilesPath = "api/profiles";
    private const string ParentalServicesPath = "parental-control/services";
    private readonly HttpClient _httpClient;
    private readonly Uri _baseAddress;

    public NextDnsClient(HttpClient httpClient)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        if (httpClient.BaseAddress is not { Scheme: "http" or "https" } baseAddress ||
            baseAddress.Query.Length != 0 || baseAddress.Fragment.Length != 0)
            throw new ArgumentException("Set BaseAddress to the NextDnsService HTTP or HTTPS URL.", nameof(httpClient));

        _httpClient = httpClient;
        _baseAddress = new Uri(baseAddress.AbsoluteUri.TrimEnd('/') + "/");
    }

    public Task<HealthStatus> GetHealthAsync(CancellationToken cancellationToken = default) =>
        GetAsync<HealthStatus>("api/health", cancellationToken);

    public Task<IReadOnlyList<Profile>> ListProfilesAsync(CancellationToken cancellationToken = default) =>
        GetAsync<IReadOnlyList<Profile>>(ProfilesPath, cancellationToken);

    public Task<Profile> GetProfileAsync(string profileId, CancellationToken cancellationToken = default) =>
        GetAsync<Profile>(ProfilePath(profileId), cancellationToken);

    public Task<Profile> CreateProfileAsync(CreateProfileRequest request, CancellationToken cancellationToken = default) =>
        ReadAsync<Profile>(HttpMethod.Post, ProfilesPath, JsonContent.Create(request), cancellationToken);

    public Task UpdateProfileAsync(string profileId, UpdateProfileRequest request, CancellationToken cancellationToken = default) =>
        WriteAsync(HttpMethod.Patch, ProfilePath(profileId), JsonContent.Create(request), cancellationToken);

    public Task DeleteProfileAsync(string profileId, CancellationToken cancellationToken = default) =>
        WriteAsync(HttpMethod.Delete, ProfilePath(profileId), null, cancellationToken);

    public Task<IReadOnlyList<BlocklistEntry>> ListBlocklistsAsync(string profileId, CancellationToken cancellationToken = default) =>
        GetAsync<IReadOnlyList<BlocklistEntry>>(ProfilePath(profileId, "blocklists"), cancellationToken);

    public Task<IReadOnlyList<ParentalServiceCatalogEntry>> ListParentalServiceCatalogAsync(CancellationToken cancellationToken = default) =>
        GetAsync<IReadOnlyList<ParentalServiceCatalogEntry>>($"api/{ParentalServicesPath}", cancellationToken);

    public Task<IReadOnlyList<ParentalServiceEntry>> ListParentalServicesAsync(string profileId, CancellationToken cancellationToken = default) =>
        GetAsync<IReadOnlyList<ParentalServiceEntry>>(ProfilePath(profileId, ParentalServicesPath), cancellationToken);

    public Task AddParentalServiceAsync(string profileId, ParentalServiceEntry entry, CancellationToken cancellationToken = default) =>
        WriteAsync(HttpMethod.Post, ProfilePath(profileId, ParentalServicesPath), JsonContent.Create(entry), cancellationToken);

    public Task UpdateParentalServiceAsync(
        string profileId, string id, UpdateParentalServiceRequest request, CancellationToken cancellationToken = default) =>
        WriteAsync(HttpMethod.Patch, ProfilePath(profileId, ParentalServicesPath, id), JsonContent.Create(request), cancellationToken);

    public Task RemoveParentalServiceAsync(string profileId, string id, CancellationToken cancellationToken = default) =>
        WriteAsync(HttpMethod.Delete, ProfilePath(profileId, ParentalServicesPath, id), null, cancellationToken);

    public Task<IReadOnlyList<DomainListEntry>> ListAllowlistAsync(string profileId, CancellationToken cancellationToken = default) =>
        GetAsync<IReadOnlyList<DomainListEntry>>(ProfilePath(profileId, "allowlist"), cancellationToken);

    public Task AddToAllowlistAsync(string profileId, DomainListEntry entry, CancellationToken cancellationToken = default) =>
        WriteAsync(HttpMethod.Post, ProfilePath(profileId, "allowlist"), JsonContent.Create(entry), cancellationToken);

    public Task UpdateAllowlistEntryAsync(
        string profileId, string domain, UpdateDomainListEntryRequest request, CancellationToken cancellationToken = default) =>
        WriteAsync(HttpMethod.Patch, ProfilePath(profileId, "allowlist", domain), JsonContent.Create(request), cancellationToken);

    public Task RemoveFromAllowlistAsync(string profileId, string domain, CancellationToken cancellationToken = default) =>
        WriteAsync(HttpMethod.Delete, ProfilePath(profileId, "allowlist", domain), null, cancellationToken);

    public Task ReplaceAllowlistAsync(
        string profileId, IReadOnlyList<DomainListEntry> entries, CancellationToken cancellationToken = default) =>
        WriteAsync(HttpMethod.Put, ProfilePath(profileId, "allowlist"), JsonContent.Create(entries), cancellationToken);

    public Task<IReadOnlyList<DomainListEntry>> ListDenylistAsync(string profileId, CancellationToken cancellationToken = default) =>
        GetAsync<IReadOnlyList<DomainListEntry>>(ProfilePath(profileId, "denylist"), cancellationToken);

    public Task AddToDenylistAsync(string profileId, DomainListEntry entry, CancellationToken cancellationToken = default) =>
        WriteAsync(HttpMethod.Post, ProfilePath(profileId, "denylist"), JsonContent.Create(entry), cancellationToken);

    public Task UpdateDenylistEntryAsync(
        string profileId, string domain, UpdateDomainListEntryRequest request, CancellationToken cancellationToken = default) =>
        WriteAsync(HttpMethod.Patch, ProfilePath(profileId, "denylist", domain), JsonContent.Create(request), cancellationToken);

    public Task RemoveFromDenylistAsync(string profileId, string domain, CancellationToken cancellationToken = default) =>
        WriteAsync(HttpMethod.Delete, ProfilePath(profileId, "denylist", domain), null, cancellationToken);

    public Task ReplaceDenylistAsync(
        string profileId, IReadOnlyList<DomainListEntry> entries, CancellationToken cancellationToken = default) =>
        WriteAsync(HttpMethod.Put, ProfilePath(profileId, "denylist"), JsonContent.Create(entries), cancellationToken);

    public Task<AnalyticsResponse<AnalyticsStatus<long>>> GetStatusAsync(
        string profileId, AnalyticsQuery? query = null,
        CancellationToken cancellationToken = default) =>
        GetAnalyticsAsync<AnalyticsStatus<long>>(profileId, "status", query, cancellationToken);

    public Task<AnalyticsResponse<AnalyticsStatus<IReadOnlyList<long>>>> GetStatusSeriesAsync(
        string profileId, AnalyticsQuery? query = null, AnalyticsSeriesQuery? series = null,
        CancellationToken cancellationToken = default) =>
        GetAnalyticsAsync<AnalyticsStatus<IReadOnlyList<long>>>(profileId, "status/series", query, cancellationToken, series);

    public Task<AnalyticsResponse<AnalyticsDomain<long>>> GetDomainsAsync(
        string profileId, AnalyticsQuery? query = null,
        string? status = null, bool? root = null,
        CancellationToken cancellationToken = default) =>
        GetAnalyticsAsync<AnalyticsDomain<long>>(profileId, "domains", query, cancellationToken, status: status, root: root);

    public Task<AnalyticsResponse<AnalyticsReason<long>>> GetReasonsAsync(
        string profileId, AnalyticsQuery? query = null,
        CancellationToken cancellationToken = default) =>
        GetAnalyticsAsync<AnalyticsReason<long>>(profileId, "reasons", query, cancellationToken);

    public Task<AnalyticsResponse<AnalyticsReason<IReadOnlyList<long>>>> GetReasonsSeriesAsync(
        string profileId, AnalyticsQuery? query = null, AnalyticsSeriesQuery? series = null,
        CancellationToken cancellationToken = default) =>
        GetAnalyticsAsync<AnalyticsReason<IReadOnlyList<long>>>(profileId, "reasons/series", query, cancellationToken, series);

    public Task<AnalyticsResponse<AnalyticsIp<long>>> GetIpsAsync(
        string profileId, AnalyticsQuery? query = null,
        CancellationToken cancellationToken = default) =>
        GetAnalyticsAsync<AnalyticsIp<long>>(profileId, "ips", query, cancellationToken);

    public Task<AnalyticsResponse<AnalyticsIp<IReadOnlyList<long>>>> GetIpsSeriesAsync(
        string profileId, AnalyticsQuery? query = null, AnalyticsSeriesQuery? series = null,
        CancellationToken cancellationToken = default) =>
        GetAnalyticsAsync<AnalyticsIp<IReadOnlyList<long>>>(profileId, "ips/series", query, cancellationToken, series);

    public Task<AnalyticsResponse<AnalyticsDevice<long>>> GetDevicesAsync(
        string profileId, AnalyticsQuery? query = null,
        CancellationToken cancellationToken = default) =>
        GetAnalyticsAsync<AnalyticsDevice<long>>(profileId, "devices", query, cancellationToken);

    public Task<AnalyticsResponse<AnalyticsDevice<IReadOnlyList<long>>>> GetDevicesSeriesAsync(
        string profileId, AnalyticsQuery? query = null, AnalyticsSeriesQuery? series = null,
        CancellationToken cancellationToken = default) =>
        GetAnalyticsAsync<AnalyticsDevice<IReadOnlyList<long>>>(profileId, "devices/series", query, cancellationToken, series);

    public Task<AnalyticsResponse<AnalyticsProtocol<long>>> GetProtocolsAsync(
        string profileId, AnalyticsQuery? query = null,
        CancellationToken cancellationToken = default) =>
        GetAnalyticsAsync<AnalyticsProtocol<long>>(profileId, "protocols", query, cancellationToken);

    public Task<AnalyticsResponse<AnalyticsProtocol<IReadOnlyList<long>>>> GetProtocolsSeriesAsync(
        string profileId, AnalyticsQuery? query = null, AnalyticsSeriesQuery? series = null,
        CancellationToken cancellationToken = default) =>
        GetAnalyticsAsync<AnalyticsProtocol<IReadOnlyList<long>>>(profileId, "protocols/series", query, cancellationToken, series);

    public Task<AnalyticsResponse<AnalyticsQueryType<long>>> GetQueryTypesAsync(
        string profileId, AnalyticsQuery? query = null,
        CancellationToken cancellationToken = default) =>
        GetAnalyticsAsync<AnalyticsQueryType<long>>(profileId, "queryTypes", query, cancellationToken);

    public Task<AnalyticsResponse<AnalyticsQueryType<IReadOnlyList<long>>>> GetQueryTypesSeriesAsync(
        string profileId, AnalyticsQuery? query = null, AnalyticsSeriesQuery? series = null,
        CancellationToken cancellationToken = default) =>
        GetAnalyticsAsync<AnalyticsQueryType<IReadOnlyList<long>>>(profileId, "queryTypes/series", query, cancellationToken, series);

    public Task<AnalyticsResponse<AnalyticsIpVersion<long>>> GetIpVersionsAsync(
        string profileId, AnalyticsQuery? query = null,
        CancellationToken cancellationToken = default) =>
        GetAnalyticsAsync<AnalyticsIpVersion<long>>(profileId, "ipVersions", query, cancellationToken);

    public Task<AnalyticsResponse<AnalyticsIpVersion<IReadOnlyList<long>>>> GetIpVersionsSeriesAsync(
        string profileId, AnalyticsQuery? query = null, AnalyticsSeriesQuery? series = null,
        CancellationToken cancellationToken = default) =>
        GetAnalyticsAsync<AnalyticsIpVersion<IReadOnlyList<long>>>(profileId, "ipVersions/series", query, cancellationToken, series);

    public Task<AnalyticsResponse<AnalyticsDnssec<long>>> GetDnssecAsync(
        string profileId, AnalyticsQuery? query = null,
        CancellationToken cancellationToken = default) =>
        GetAnalyticsAsync<AnalyticsDnssec<long>>(profileId, "dnssec", query, cancellationToken);

    public Task<AnalyticsResponse<AnalyticsDnssec<IReadOnlyList<long>>>> GetDnssecSeriesAsync(
        string profileId, AnalyticsQuery? query = null, AnalyticsSeriesQuery? series = null,
        CancellationToken cancellationToken = default) =>
        GetAnalyticsAsync<AnalyticsDnssec<IReadOnlyList<long>>>(profileId, "dnssec/series", query, cancellationToken, series);

    public Task<AnalyticsResponse<AnalyticsEncryption<long>>> GetEncryptionAsync(
        string profileId, AnalyticsQuery? query = null,
        CancellationToken cancellationToken = default) =>
        GetAnalyticsAsync<AnalyticsEncryption<long>>(profileId, "encryption", query, cancellationToken);

    public Task<AnalyticsResponse<AnalyticsEncryption<IReadOnlyList<long>>>> GetEncryptionSeriesAsync(
        string profileId, AnalyticsQuery? query = null, AnalyticsSeriesQuery? series = null,
        CancellationToken cancellationToken = default) =>
        GetAnalyticsAsync<AnalyticsEncryption<IReadOnlyList<long>>>(profileId, "encryption/series", query, cancellationToken, series);

    public Task<AnalyticsResponse<AnalyticsDestinationCountry<long>>> GetDestinationCountriesAsync(
        string profileId, AnalyticsQuery? query = null,
        CancellationToken cancellationToken = default) =>
        GetAnalyticsAsync<AnalyticsDestinationCountry<long>>(profileId, "destinations/countries", query, cancellationToken);

    public Task<AnalyticsResponse<AnalyticsDestinationCountry<IReadOnlyList<long>>>> GetDestinationCountriesSeriesAsync(
        string profileId, AnalyticsQuery? query = null, AnalyticsSeriesQuery? series = null,
        CancellationToken cancellationToken = default) =>
        GetAnalyticsAsync<AnalyticsDestinationCountry<IReadOnlyList<long>>>(profileId, "destinations/countries/series", query, cancellationToken, series);

    public Task<AnalyticsResponse<AnalyticsDestinationCompany<long>>> GetDestinationCompaniesAsync(
        string profileId, AnalyticsQuery? query = null,
        CancellationToken cancellationToken = default) =>
        GetAnalyticsAsync<AnalyticsDestinationCompany<long>>(profileId, "destinations/companies", query, cancellationToken);

    public Task<AnalyticsResponse<AnalyticsDestinationCompany<IReadOnlyList<long>>>> GetDestinationCompaniesSeriesAsync(
        string profileId, AnalyticsQuery? query = null, AnalyticsSeriesQuery? series = null,
        CancellationToken cancellationToken = default) =>
        GetAnalyticsAsync<AnalyticsDestinationCompany<IReadOnlyList<long>>>(profileId, "destinations/companies/series", query, cancellationToken, series);

    private Task<AnalyticsResponse<TRow>> GetAnalyticsAsync<TRow>(
        string profileId, string report, AnalyticsQuery? query, CancellationToken cancellationToken,
        AnalyticsSeriesQuery? series = null, string? status = null, bool? root = null)
    {
        var parameters = new (string Name, string? Value)[]
        {
            ("from", query?.From),
            ("to", query?.To),
            ("device", query?.Device),
            ("cursor", query?.Cursor),
            ("limit", query?.Limit?.ToString(CultureInfo.InvariantCulture)),
            ("interval", series?.Interval),
            ("alignment", series?.Alignment),
            ("timezone", series?.Timezone),
            ("partials", series?.Partials),
            ("status", status),
            ("root", root?.ToString().ToLowerInvariant())
        };
        var queryString = string.Join("&", parameters.Where(parameter => parameter.Value is not null)
            .Select(parameter => $"{parameter.Name}={Uri.EscapeDataString(parameter.Value!)}"));
        var path = ProfilePath(profileId, $"analytics/{report}");
        if (queryString.Length != 0)
            path += $"?{queryString}";

        return GetAsync<AnalyticsResponse<TRow>>(path, cancellationToken);
    }

    private Task<T> GetAsync<T>(string path, CancellationToken cancellationToken) =>
        ReadAsync<T>(HttpMethod.Get, path, null, cancellationToken);

    private async Task<T> ReadAsync<T>(
        HttpMethod method, string path, HttpContent? content, CancellationToken cancellationToken)
    {
        using var request = CreateRequest(method, path, content);
        using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
            .ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>(cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidDataException("NextDnsService returned an empty JSON response.");
    }

    private async Task WriteAsync(HttpMethod method, string path, HttpContent? content, CancellationToken cancellationToken)
    {
        using var request = CreateRequest(method, path, content);
        using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
            .ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
    }

    private HttpRequestMessage CreateRequest(HttpMethod method, string path, HttpContent? content) =>
        new(method, new Uri(_baseAddress, path)) { Content = content };

    private static string ProfilePath(string profileId) => $"{ProfilesPath}/{EscapeSegment(profileId)}";

    private static string ProfilePath(string profileId, string collection) => $"{ProfilePath(profileId)}/{collection}";

    private static string ProfilePath(string profileId, string collection, string entry) =>
        $"{ProfilePath(profileId, collection)}/{EscapeSegment(entry)}";

    private static string EscapeSegment(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        if (value is "." or "..")
            throw new ArgumentException("A route identifier cannot be a relative path segment.", nameof(value));

        return Uri.EscapeDataString(value);
    }
}
