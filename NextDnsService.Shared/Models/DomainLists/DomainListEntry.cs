using System.ComponentModel.DataAnnotations;

namespace NextDnsService.Models.DomainLists;

public sealed class DomainListEntry
{
    public const string DomainPattern = "^[a-z0-9](?:[a-z0-9-]{0,61}[a-z0-9])?(?:\\.[a-z0-9](?:[a-z0-9-]{0,61}[a-z0-9])?)*$";

    [Required]
    [StringLength(253)]
    [RegularExpression(DomainPattern)]
    public required string Id { get; init; }

    public bool Active { get; init; } = true;
}
