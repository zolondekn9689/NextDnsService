using System.Globalization;
using System.Net.Http.Json;
using Microsoft.AspNetCore.WebUtilities;
using NextDnsService.Models.Analytics;

namespace NextDnsService.Services;

public sealed class AnalyticsService(HttpClient client)
{
    internal async Task<AnalyticsResponse<TRow>> GetAsync<TRow>(
        string profileId,
        string report,
        AnalyticsQuery query,
        CancellationToken cancellationToken,
        AnalyticsSeriesQuery? series = null,
        string? destinationType = null,
        string? status = null,
        bool? root = null)
    {
        var path = $"profiles/{profileId}/analytics/{report}";
        if (series is not null)
            path += ";series";

        var parameters = new Dictionary<string, string?>
        {
            ["from"] = query.From,
            ["to"] = query.To,
            ["device"] = query.Device,
            ["limit"] = query.Limit?.ToString(CultureInfo.InvariantCulture),
            ["cursor"] = query.Cursor,
            ["type"] = destinationType,
            ["status"] = status,
            ["root"] = root is null ? null : root.Value ? "true" : "false",
            ["interval"] = series?.Interval,
            ["alignment"] = series?.Alignment,
            ["timezone"] = series?.Timezone,
            ["partials"] = series?.Partials
        };

        using var response = await client.GetAsync(QueryHelpers.AddQueryString(path, parameters), cancellationToken);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<AnalyticsResponse<TRow>>(cancellationToken);
        return result is { Data: not null }
            ? result
            : throw new InvalidDataException("NextDNS returned no analytics data.");
    }
}
