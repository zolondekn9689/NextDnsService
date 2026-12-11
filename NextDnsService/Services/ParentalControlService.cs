using System.Net.Http.Json;
using NextDnsService.Models.ParentalControl;

namespace NextDnsService.Services;

public sealed class ParentalControlService(HttpClient client)
{
    private const string ServicesPath = "parentalControl/services";

    internal Task<IReadOnlyList<ParentalServiceCatalogEntry>> ListCatalogAsync(CancellationToken cancellationToken) =>
        ReadAsync<ParentalServiceCatalogEntry>(ServicesPath, cancellationToken);

    internal Task<IReadOnlyList<ParentalServiceEntry>> ListAsync(string profileId, CancellationToken cancellationToken) =>
        ReadAsync<ParentalServiceEntry>(ProfilePath(profileId), cancellationToken);

    internal async Task AddAsync(string profileId, ParentalServiceEntry entry, CancellationToken cancellationToken)
    {
        using var response = await client.PostAsJsonAsync(ProfilePath(profileId), entry, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    internal async Task UpdateAsync(
        string profileId, string id, UpdateParentalServiceRequest request, CancellationToken cancellationToken)
    {
        using var response = await client.PatchAsJsonAsync(EntryPath(profileId, id), request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    internal async Task RemoveAsync(string profileId, string id, CancellationToken cancellationToken)
    {
        using var response = await client.DeleteAsync(EntryPath(profileId, id), cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    private async Task<IReadOnlyList<T>> ReadAsync<T>(string path, CancellationToken cancellationToken)
    {
        using var response = await client.GetAsync(path, cancellationToken);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<ParentalServicesResponse<T>>(cancellationToken);
        return result?.Data ?? throw new InvalidDataException("NextDNS returned no parental-control services.");
    }

    private static string ProfilePath(string profileId) => $"profiles/{Uri.EscapeDataString(profileId)}/{ServicesPath}";

    private static string EntryPath(string profileId, string id) => $"{ProfilePath(profileId)}/{Uri.EscapeDataString(id)}";
}
