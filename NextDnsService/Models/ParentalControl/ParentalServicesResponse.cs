namespace NextDnsService.Models.ParentalControl;

internal sealed record ParentalServicesResponse<T>(IReadOnlyList<T>? Data);
