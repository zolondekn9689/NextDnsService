using Microsoft.AspNetCore.Mvc;
using NextDnsService.Services;

namespace NextDnsService.Controllers;

[Route("api/profiles/{profileId}/allowlist")]
public sealed class AllowlistController(DomainListService service) : DomainListControllerBase(service, "allowlist")
{
}
