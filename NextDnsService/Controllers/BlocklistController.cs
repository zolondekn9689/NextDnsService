using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using NextDnsService.Models.Blocklists;
using NextDnsService.Services;

namespace NextDnsService.Controllers;

[ApiController]
[Route("api/profiles/{profileId}/blocklists")]
[NextDnsUpstreamErrors]
public sealed class BlocklistController(BlocklistService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<IReadOnlyList<BlocklistEntry>> List(
        [RegularExpression("^[a-zA-Z0-9]+$")] string profileId, CancellationToken cancellationToken) =>
        service.ListAsync(profileId, cancellationToken);
}
