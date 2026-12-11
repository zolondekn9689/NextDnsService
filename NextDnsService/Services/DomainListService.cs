using System.Net;
using System.Net.Http.Json;
using NextDnsService.Models.DomainLists;

namespace NextDnsService.Services;

public sealed class DomainListService(HttpClient client)
{
    internal async Task<IReadOnlyList<DomainListEntry>> ListAsync(
        string profileId, string list, CancellationToken cancellationToken)
    {
        using var response = await client.GetAsync(CollectionPath(profileId, list), cancellationToken);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<DomainListResponse>(cancellationToken);
        return result?.Data ?? throw new InvalidDataException("NextDNS returned no domain list.");
    }

    internal Task AddAsync(string profileId, string list, DomainListEntry entry, CancellationToken cancellationToken) =>
        WriteAsync(HttpMethod.Post, CollectionPath(profileId, list), JsonContent.Create(entry), cancellationToken);

    internal Task UpdateAsync(
        string profileId, string list, string domain, UpdateDomainListEntryRequest request, CancellationToken cancellationToken) =>
        WriteAsync(HttpMethod.Patch, EntryPath(profileId, list, domain), JsonContent.Create(request), cancellationToken);

    internal Task DeleteAsync(string profileId, string list, string domain, CancellationToken cancellationToken) =>
        WriteAsync(HttpMethod.Delete, EntryPath(profileId, list, domain), null, cancellationToken);

    internal Task ReplaceAsync(
        string profileId, string list, DomainListEntry[] entries, CancellationToken cancellationToken) =>
        WriteAsync(HttpMethod.Put, CollectionPath(profileId, list), JsonContent.Create(entries), cancellationToken);

    private async Task WriteAsync(HttpMethod method, string path, HttpContent? content, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, path) { Content = content };
        using var response = await client.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        if (response.StatusCode == HttpStatusCode.NoContent)
            return;

        var result = await response.Content.ReadFromJsonAsync<DomainListResponse>(cancellationToken);
        if (result?.Errors?.Any(error => error.Code == "duplicate") == true)
            throw new HttpRequestException("The domain is already in the list.", null, HttpStatusCode.Conflict);

        throw new InvalidDataException("NextDNS returned an unexpected response for the domain list write.");
    }

    private static string CollectionPath(string profileId, string list) =>
        $"profiles/{Uri.EscapeDataString(profileId)}/{list}";

    private static string EntryPath(string profileId, string list, string domain) =>
        $"{CollectionPath(profileId, list)}/{Uri.EscapeDataString(domain)}";
}
