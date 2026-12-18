using Microsoft.AspNetCore.Mvc;
using ReturnToIman.Application.Features.Stats;

namespace ReturnToIman.Api.Controllers;

[ApiController]
[Route("api/stats")]
[Produces("application/json")]
public class StatsController(IStatsService stats) : ControllerBase
{
    [HttpGet]
    public Task<SiteStatsDto> Get(CancellationToken ct) => stats.GetAsync(ct);
}
