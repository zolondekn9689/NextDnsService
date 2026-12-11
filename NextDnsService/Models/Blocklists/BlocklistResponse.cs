namespace NextDnsService.Models.Blocklists;

internal sealed record BlocklistResponse(IReadOnlyList<BlocklistEntry>? Data);
