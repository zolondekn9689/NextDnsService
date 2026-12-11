namespace NextDnsService.Models.ParentalControl;

public sealed class UpdateParentalServiceRequest
{
    public required bool Active { get; init; }
    public required bool Recreation { get; init; }
}
