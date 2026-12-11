using Microsoft.AspNetCore.Mvc;
using NextDnsService.Services;

namespace NextDnsService.Controllers;

[Route("api/profiles/{profileId}/denylist")]
public sealed class DenylistController(DomainListService service) : DomainListControllerBase(service, "denylist")
{
}
