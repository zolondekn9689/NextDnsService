using System.Net.Http.Json;
using NextDnsService.Models.Blocklists;

namespace NextDnsService.Services;

public sealed class BlocklistService(HttpClient client)
{
    internal async Task<IReadOnlyList<BlocklistEntry>> ListAsync(string profileId, CancellationToken cancellationToken)
    {
        var path = $"profiles/{Uri.EscapeDataString(profileId)}/privacy/blocklists";
        using var response = await client.GetAsync(path, cancellationToken);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<BlocklistResponse>(cancellationToken);
        return result?.Data ?? throw new InvalidDataException("NextDNS returned no blocklist data.");
    }
}
