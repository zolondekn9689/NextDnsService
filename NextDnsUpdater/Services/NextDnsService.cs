using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using NextDnsUpdater.Models;

namespace NextDnsUpdater.Services;

public sealed class NextDnsService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly ILogger<NextDnsService>? _logger;

    public NextDnsService(HttpClient httpClient, string apiKey, ILogger<NextDnsService>? logger = null)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        ArgumentException.ThrowIfNullOrWhiteSpace(apiKey);
        _httpClient = httpClient;
        _httpClient.BaseAddress ??= new Uri("https://api.nextdns.io/");
        _apiKey = apiKey;
        _logger = logger;
    }

    public Task<IReadOnlyList<Profile>> GetProfilesAsync(CancellationToken cancellationToken = default) =>
        GetAllPagesAsync<Profile>("profiles", cancellationToken);

    public Task<IReadOnlyList<BlacklistEntry>> GetBlacklistAsync(string profileId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(profileId);
        return GetAllPagesAsync<BlacklistEntry>($"profiles/{Uri.EscapeDataString(profileId)}/denylist", cancellationToken);
    }

    public Task<IReadOnlyList<DenylistEntry>> GetDenylistAsync(string profileId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(profileId);
        return GetAllPagesAsync<DenylistEntry>($"profiles/{Uri.EscapeDataString(profileId)}/denylist", cancellationToken);
    }

    public Task<IReadOnlyList<AllowlistEntry>> GetAllowlistAsync(string profileId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(profileId);
        return GetAllPagesAsync<AllowlistEntry>($"profiles/{Uri.EscapeDataString(profileId)}/allowlist", cancellationToken);
    }

    public Task AddToDenylistAsync(string profileId, string domain, CancellationToken cancellationToken = default) =>
        AddToListAsync("denylist", profileId, domain, cancellationToken);

    public Task RemoveFromDenylistAsync(string profileId, string domain, CancellationToken cancellationToken = default) =>
        RemoveFromListAsync("denylist", profileId, domain, cancellationToken);

    public Task AddToAllowlistAsync(string profileId, string domain, CancellationToken cancellationToken = default) =>
        AddToListAsync("allowlist", profileId, domain, cancellationToken);

    public Task RemoveFromAllowlistAsync(string profileId, string domain, CancellationToken cancellationToken = default) =>
        RemoveFromListAsync("allowlist", profileId, domain, cancellationToken);

    private async Task<IReadOnlyList<T>> GetAllPagesAsync<T>(string endpoint, CancellationToken cancellationToken)
    {
        var items = new List<T>();
        string? cursor = null;
        do
        {
            var path = endpoint + (cursor is null ? "" : $"?cursor={Uri.EscapeDataString(cursor)}");
            var response = await SendAsync(HttpMethod.Get, path, null, cancellationToken);
            if (response.Data.ValueKind != JsonValueKind.Array)
                throw new InvalidOperationException("NextDNS returned an unexpected list response.");
            var page = response.Data.Deserialize<List<T>>(JsonOptions)
                ?? throw new InvalidOperationException("NextDNS returned an unexpected list response.");
            items.AddRange(page);
            cursor = response.Meta?.Pagination?.Cursor;
        } while (!string.IsNullOrEmpty(cursor));
        return items;
    }

    public Task AddToBlacklistAsync(string profileId, string domain, CancellationToken cancellationToken = default) =>
        AddToDenylistAsync(profileId, domain, cancellationToken);

    public Task RemoveFromBlacklistAsync(string profileId, string domain, CancellationToken cancellationToken = default) =>
        RemoveFromDenylistAsync(profileId, domain, cancellationToken);

    private async Task AddToListAsync(string list, string profileId, string domain, CancellationToken cancellationToken)
    {
        ValidateArguments(profileId, domain);
        await SendAsync(HttpMethod.Post, $"profiles/{Uri.EscapeDataString(profileId)}/{list}",
            JsonContent.Create(new { id = domain, active = true }), cancellationToken);
    }

    private async Task RemoveFromListAsync(string list, string profileId, string domain, CancellationToken cancellationToken)
    {
        ValidateArguments(profileId, domain);
        await SendAsync(HttpMethod.Delete,
            $"profiles/{Uri.EscapeDataString(profileId)}/{list}/{Uri.EscapeDataString(domain)}", null, cancellationToken);
    }

    private async Task<ApiResponse> SendAsync(HttpMethod method, string path, HttpContent? content, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, path) { Content = content };
        request.Headers.Add("X-Api-Key", _apiKey);
        _logger?.LogInformation("Sending NextDNS {Method} request.", method);
        using var response = await _httpClient.SendAsync(request, cancellationToken);
        _logger?.LogInformation("NextDNS {Method} response: {StatusCode}.", method, (int)response.StatusCode);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        ApiResponse? result = null;
        if (!string.IsNullOrWhiteSpace(body))
        {
            try { result = JsonSerializer.Deserialize<ApiResponse>(body, JsonOptions); }
            catch (JsonException) when (!response.IsSuccessStatusCode) { }
        }

        if (result?.Errors is { Length: > 0 })
            throw new HttpRequestException($"NextDNS API error: {string.Join(", ", result.Errors.Select(e => e.Detail ?? e.Code ?? "Unknown error"))}", null, response.StatusCode);
        response.EnsureSuccessStatusCode();
        return result ?? new ApiResponse();
    }

    private static void ValidateArguments(string profileId, string domain)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(profileId);
        ArgumentException.ThrowIfNullOrWhiteSpace(domain);
    }

    private sealed class ApiResponse
    {
        public JsonElement Data { get; set; }
        public ApiMeta? Meta { get; set; }
        public ApiError[]? Errors { get; set; }
    }
    private sealed class ApiMeta { public ApiPagination? Pagination { get; set; } }
    private sealed class ApiPagination { public string? Cursor { get; set; } }
    private sealed class ApiError { public string? Code { get; set; } public string? Detail { get; set; } }
}
