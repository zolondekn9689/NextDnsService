using System.Text.Json;
using System.Text.Json.Serialization;

namespace NextDnsService.Models;

public sealed class Profile
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public string? Fingerprint { get; init; }
    public string? Role { get; init; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? Configuration { get; init; }
}
