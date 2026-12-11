using System.Net.Http.Json;
using System.Text.Json;
using NextDnsService.Models;

namespace NextDnsService.Services;

public sealed class ProfileService(HttpClient client)
{
    public async Task<IReadOnlyList<Profile>> ListProfiles(CancellationToken cancellationToken = default)
    {
        var profiles = new List<Profile>();
        var cursors = new HashSet<string>(StringComparer.Ordinal);
        string? cursor = null;

        do
        {
            var path = cursor is null ? "profiles" : $"profiles?cursor={Uri.EscapeDataString(cursor)}";
            using var response = await SendAsync(HttpMethod.Get, path, null, cancellationToken);
            var page = await ReadAsync<List<Profile>>(response, cancellationToken);
            profiles.AddRange(page.Data);
            cursor = page.Meta?.Pagination?.Cursor;
            if (!string.IsNullOrEmpty(cursor) && !cursors.Add(cursor))
                throw new InvalidDataException("NextDNS returned a repeated pagination cursor.");
        }
        while (!string.IsNullOrEmpty(cursor));

        return profiles;
    }

    public Task<Profile> GetProfile(string id, CancellationToken cancellationToken = default) =>
        ReadProfileAsync(HttpMethod.Get, ProfilePath(id), null, cancellationToken);

    public Task<Profile> CreateProfile(CreateProfileRequest request, CancellationToken cancellationToken = default) =>
        ReadProfileAsync(HttpMethod.Post, "profiles", JsonContent.Create(request), cancellationToken);

    public async Task UpdateProfile(string id, UpdateProfileRequest request, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(HttpMethod.Patch, ProfilePath(id), JsonContent.Create(request), cancellationToken);
    }

    public async Task DeleteProfile(string id, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(HttpMethod.Delete, ProfilePath(id), null, cancellationToken);
    }

    private async Task<Profile> ReadProfileAsync(
        HttpMethod method, string path, HttpContent? content, CancellationToken cancellationToken)
    {
        using var response = await SendAsync(method, path, content, cancellationToken);
        return (await ReadAsync<Profile>(response, cancellationToken)).Data;
    }

    private async Task<HttpResponseMessage> SendAsync(
        HttpMethod method, string path, HttpContent? content, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, path) { Content = content };
        var response = await client.SendAsync(request, cancellationToken);
        if (response.IsSuccessStatusCode)
            return response;

        var status = response.StatusCode;
        response.Dispose();
        throw new HttpRequestException("NextDNS rejected the profile request.", null, status);
    }

    private static async Task<ProfileApiResponse<T>> ReadAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        var result = await response.Content.ReadFromJsonAsync<ProfileApiResponse<T>>(cancellationToken);
        return result is { Data: not null } ? result : throw new InvalidDataException("NextDNS returned no profile data.");
    }

    private static string ProfilePath(string id)
    {
        if (string.IsNullOrWhiteSpace(id) || !id.All(char.IsAsciiLetterOrDigit))
            throw new ArgumentException("A profile ID must contain only ASCII letters and digits.", nameof(id));

        return $"profiles/{id}";
    }
}
