using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using NextDnsService.Models;
using NextDnsService.Services;

namespace NextDnsService.Controllers;

[ApiController]
[Route("api/profiles")]
[NextDnsUpstreamErrors]
public sealed class ProfileController(ProfileService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Profile>>> ListProfiles(CancellationToken cancellationToken) =>
        Ok(await service.ListProfiles(cancellationToken));

    [HttpGet("~/list")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public Task<ActionResult<IReadOnlyList<Profile>>> ListProfilesAtOriginalRoute(CancellationToken cancellationToken) =>
        ListProfiles(cancellationToken);

    [HttpGet("{id}")]
    public async Task<ActionResult<Profile>> GetProfile(
        [RegularExpression("^[a-zA-Z0-9]+$")] string id, CancellationToken cancellationToken) =>
        Ok(await service.GetProfile(id, cancellationToken));

    [HttpPost]
    [ProducesResponseType<Profile>(StatusCodes.Status201Created)]
    public async Task<ActionResult<Profile>> CreateProfile(CreateProfileRequest request, CancellationToken cancellationToken)
    {
        var profile = await service.CreateProfile(request, cancellationToken);
        return CreatedAtAction(nameof(GetProfile), new { id = profile.Id }, profile);
    }

    [HttpPatch("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateProfile(
        [RegularExpression("^[a-zA-Z0-9]+$")] string id, UpdateProfileRequest request, CancellationToken cancellationToken)
    {
        if ((request.Name is not null && string.IsNullOrWhiteSpace(request.Name)) ||
            (request.Name is null && request.Configuration?.Count is not > 0))
            return BadRequest(new ProblemDetails { Title = "Provide a nonblank name or profile configuration to update." });

        await service.UpdateProfile(id, request, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteProfile(
        [RegularExpression("^[a-zA-Z0-9]+$")] string id, CancellationToken cancellationToken)
    {
        await service.DeleteProfile(id, cancellationToken);
        return NoContent();
    }
}
