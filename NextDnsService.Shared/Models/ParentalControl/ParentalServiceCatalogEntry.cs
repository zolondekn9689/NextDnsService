using System.Text.Json;
using System.Text.Json.Serialization;

namespace NextDnsService.Models.ParentalControl;

public sealed class ParentalServiceCatalogEntry
{
    public required string Id { get; init; }
    public string? Name { get; init; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? Details { get; init; }
}
