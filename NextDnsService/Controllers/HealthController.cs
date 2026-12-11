using Microsoft.AspNetCore.Mvc;
using NextDnsService.Models;

namespace NextDnsService.Controllers;

[ApiController]
[Route("api/health")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    public HealthStatus Get() => new("ok");
}
