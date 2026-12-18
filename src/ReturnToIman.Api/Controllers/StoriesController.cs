using Microsoft.AspNetCore.Mvc;
using ReturnToIman.Application.Common.Models;
using ReturnToIman.Application.Features.Stories;

namespace ReturnToIman.Api.Controllers;

[ApiController]
[Route("api/stories")]
[Produces("application/json")]
public class StoriesController(IStoryService stories) : ControllerBase
{
    /// <summary>Published stories for the public site.</summary>
    [HttpGet]
    public Task<PagedResult<StorySummaryDto>> GetPublished([FromQuery] StoryQuery query, CancellationToken ct)
        => stories.GetPublishedAsync(query, ct);

    /// <summary>Reads a published story by slug and counts a view.</summary>
    [HttpGet("slug/{slug}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<StoryDetailDto> ReadBySlug(string slug, CancellationToken ct) => stories.ReadBySlugAsync(slug, ct);

    /// <summary>"Share Your Story": submits a story for moderation (status Pending).</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StoryDetailDto>> Submit(SubmitStoryRequest request, CancellationToken ct)
    {
        var created = await stories.SubmitAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // ---- Moderation / admin -------------------------------------------------

    /// <summary>All stories in any status (filter with <c>status</c>).</summary>
    [HttpGet("manage")]
    public Task<PagedResult<StorySummaryDto>> GetAll([FromQuery] StoryQuery query, CancellationToken ct)
        => stories.GetAllAsync(query, ct);

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<StoryDetailDto> GetById(Guid id, CancellationToken ct) => stories.GetByIdAsync(id, ct);

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<StoryDetailDto> Update(Guid id, UpdateStoryRequest request, CancellationToken ct)
        => stories.UpdateAsync(id, request, ct);

    [HttpPost("{id:guid}/publish")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<StoryDetailDto> Publish(Guid id, CancellationToken ct) => stories.PublishAsync(id, ct);

    [HttpPost("{id:guid}/reject")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<StoryDetailDto> Reject(Guid id, RejectStoryRequest request, CancellationToken ct)
        => stories.RejectAsync(id, request, ct);

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await stories.DeleteAsync(id, ct);
        return NoContent();
    }
}
