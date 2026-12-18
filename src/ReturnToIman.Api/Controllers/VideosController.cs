using Microsoft.AspNetCore.Mvc;
using ReturnToIman.Application.Common.Models;
using ReturnToIman.Application.Features.Videos;

namespace ReturnToIman.Api.Controllers;

[ApiController]
[Route("api/videos")]
[Produces("application/json")]
public class VideosController(IVideoService videos) : ControllerBase
{
    /// <summary>Published videos for the public site.</summary>
    [HttpGet]
    public Task<PagedResult<VideoDto>> GetPublished([FromQuery] VideoQuery query, CancellationToken ct)
        => videos.GetPublishedAsync(query, ct);

    /// <summary>Gets a published video and counts a view.</summary>
    [HttpPost("{id:guid}/watch")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<VideoDto> Watch(Guid id, CancellationToken ct) => videos.WatchAsync(id, ct);

    // ---- Admin ---------------------------------------------------------------

    [HttpGet("manage")]
    public Task<PagedResult<VideoDto>> GetAll([FromQuery] VideoQuery query, CancellationToken ct)
        => videos.GetAllAsync(query, ct);

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<VideoDto> GetById(Guid id, CancellationToken ct) => videos.GetByIdAsync(id, ct);

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VideoDto>> Create(SaveVideoRequest request, CancellationToken ct)
    {
        var created = await videos.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<VideoDto> Update(Guid id, SaveVideoRequest request, CancellationToken ct)
        => videos.UpdateAsync(id, request, ct);

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await videos.DeleteAsync(id, ct);
        return NoContent();
    }
}
