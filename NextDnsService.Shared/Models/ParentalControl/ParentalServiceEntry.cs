using System.ComponentModel.DataAnnotations;

namespace NextDnsService.Models.ParentalControl;

public sealed class ParentalServiceEntry
{
    public const string IdPattern = "^[a-zA-Z0-9][a-zA-Z0-9._-]*$";

    [Required]
    [RegularExpression(IdPattern)]
    public required string Id { get; init; }

    public bool Active { get; init; } = true;
    public bool Recreation { get; init; }
}
