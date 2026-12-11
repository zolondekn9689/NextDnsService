namespace NextDnsService.Services;

internal sealed record ProfileApiResponse<T>(T Data, ProfileApiMetadata? Meta);
