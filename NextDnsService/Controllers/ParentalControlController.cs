using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using NextDnsService.Models.ParentalControl;
using NextDnsService.Services;

namespace NextDnsService.Controllers;

[ApiController]
[Route("api/profiles/{profileId}/parental-control/services")]
[NextDnsUpstreamErrors]
public sealed class ParentalControlController(ParentalControlService service) : ControllerBase
{
    private const string ProfileIdPattern = "^[a-zA-Z0-9]+$";

    [HttpGet("~/api/parental-control/services")]
    public Task<IReadOnlyList<ParentalServiceCatalogEntry>> ListCatalog(CancellationToken cancellationToken) =>
        service.ListCatalogAsync(cancellationToken);

    [HttpGet]
    public Task<IReadOnlyList<ParentalServiceEntry>> List(
        [RegularExpression(ProfileIdPattern)] string profileId, CancellationToken cancellationToken) =>
        service.ListAsync(profileId, cancellationToken);

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Add(
        [RegularExpression(ProfileIdPattern)] string profileId,
        ParentalServiceEntry entry,
        CancellationToken cancellationToken)
    {
        await service.AddAsync(profileId, entry, cancellationToken);
        return NoContent();
    }

    [HttpPatch("{id}")]
    [EndpointSummary("Set whether a service is blocked and whether recreation time suspends the block.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(
        [RegularExpression(ProfileIdPattern)] string profileId,
        [RegularExpression(ParentalServiceEntry.IdPattern)] string id,
        UpdateParentalServiceRequest request,
        CancellationToken cancellationToken)
    {
        await service.UpdateAsync(profileId, id, request, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Remove(
        [RegularExpression(ProfileIdPattern)] string profileId,
        [RegularExpression(ParentalServiceEntry.IdPattern)] string id,
        CancellationToken cancellationToken)
    {
        await service.RemoveAsync(profileId, id, cancellationToken);
        return NoContent();
    }
}
