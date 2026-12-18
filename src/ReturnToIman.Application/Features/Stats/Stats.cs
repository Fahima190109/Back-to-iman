using ReturnToIman.Application.Abstractions.Persistence;
using ReturnToIman.Domain.Enums;

namespace ReturnToIman.Application.Features.Stats;

/// <summary>Numbers shown on the home page stats bar.</summary>
public record SiteStatsDto(int PublishedStories, int PendingStories, int Videos, int Categories, long TotalViews);

public interface IStatsService
{
    Task<SiteStatsDto> GetAsync(CancellationToken ct = default);
}

internal sealed class StatsService(
    IStoryRepository stories,
    IVideoRepository videos,
    ICategoryRepository categories) : IStatsService
{
    public async Task<SiteStatsDto> GetAsync(CancellationToken ct = default)
    {
        // Sequential on purpose: a DbContext does not support parallel queries.
        var published = await stories.CountAsync(StoryStatus.Published, ct);
        var pending = await stories.CountAsync(StoryStatus.Pending, ct);
        var videoCount = await videos.CountAsync(publishedOnly: true, ct);
        var categoryCount = await categories.CountAsync(ct);
        var views = await stories.TotalViewsAsync(ct) + await videos.TotalViewsAsync(ct);

        return new SiteStatsDto(published, pending, videoCount, categoryCount, views);
    }
}
