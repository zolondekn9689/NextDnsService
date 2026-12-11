namespace NextDnsService.Models.DomainLists;

internal sealed record DomainListResponse(IReadOnlyList<DomainListEntry>? Data, IReadOnlyList<DomainListError>? Errors);
