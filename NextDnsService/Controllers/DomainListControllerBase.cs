using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using NextDnsService.Models.DomainLists;
using NextDnsService.Services;

namespace NextDnsService.Controllers;

[ApiController]
[NextDnsUpstreamErrors]
public abstract class DomainListControllerBase(DomainListService service, string list) : ControllerBase
{
    private const string ProfileIdPattern = "^[a-zA-Z0-9]+$";

    [HttpGet]
    public Task<IReadOnlyList<DomainListEntry>> List(
        [RegularExpression(ProfileIdPattern)] string profileId, CancellationToken cancellationToken) =>
        service.ListAsync(profileId, list, cancellationToken);

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Add(
        [RegularExpression(ProfileIdPattern)] string profileId, DomainListEntry entry, CancellationToken cancellationToken)
    {
        await service.AddAsync(profileId, list, entry, cancellationToken);
        return NoContent();
    }

    [HttpPatch("{domain}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        [RegularExpression(ProfileIdPattern)] string profileId,
        [StringLength(253), RegularExpression(DomainListEntry.DomainPattern)] string domain,
        UpdateDomainListEntryRequest request,
        CancellationToken cancellationToken)
    {
        await service.UpdateAsync(profileId, list, domain, request, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{domain}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        [RegularExpression(ProfileIdPattern)] string profileId,
        [StringLength(253), RegularExpression(DomainListEntry.DomainPattern)] string domain,
        CancellationToken cancellationToken)
    {
        await service.DeleteAsync(profileId, list, domain, cancellationToken);
        return NoContent();
    }

    [HttpPut]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status413PayloadTooLarge)]
    public async Task<IActionResult> Replace(
        [RegularExpression(ProfileIdPattern)] string profileId,
        [FromBody, MaxLength(5000)] DomainListEntry[] entries,
        CancellationToken cancellationToken)
    {
        if (entries.Any(entry => entry is null))
            return BadRequest(new ProblemDetails { Title = "Each list entry must be a domain object." });

        await service.ReplaceAsync(profileId, list, entries, cancellationToken);
        return NoContent();
    }
}
