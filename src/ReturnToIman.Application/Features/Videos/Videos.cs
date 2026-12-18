using FluentValidation;
using ReturnToIman.Application.Abstractions.Persistence;
using ReturnToIman.Application.Common;
using ReturnToIman.Application.Common.Exceptions;
using ReturnToIman.Application.Common.Models;
using ReturnToIman.Domain.Entities;

namespace ReturnToIman.Application.Features.Videos;

public record VideoDto(
    Guid Id, string Title, string? Description, string VideoUrl, string? ThumbnailUrl, int DurationSeconds,
    bool IsPublished, int ViewCount, Guid CategoryId, string CategoryName, DateTime CreatedAt);

public record SaveVideoRequest(
    string Title, string VideoUrl, Guid CategoryId, string? Description, string? ThumbnailUrl,
    int DurationSeconds, bool IsPublished = false);

public record VideoQuery(int Page = 1, int PageSize = 12, Guid? CategoryId = null, string? Search = null);

public class SaveVideoValidator : AbstractValidator<SaveVideoRequest>
{
    public SaveVideoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(2000);
        RuleFor(x => x.VideoUrl).NotEmpty().MaximumLength(500).Must(BeAbsoluteHttpUrl)
            .WithMessage("'Video Url' must be an absolute http(s) URL.");
        RuleFor(x => x.ThumbnailUrl).MaximumLength(500).Must(u => u is null || BeAbsoluteHttpUrl(u))
            .WithMessage("'Thumbnail Url' must be an absolute http(s) URL.");
        RuleFor(x => x.CategoryId).NotEmpty();
        RuleFor(x => x.DurationSeconds).GreaterThanOrEqualTo(0);
    }

    private static bool BeAbsoluteHttpUrl(string url)
        => Uri.TryCreate(url, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
}

public interface IVideoService
{
    Task<PagedResult<VideoDto>> GetPublishedAsync(VideoQuery query, CancellationToken ct = default);
    Task<PagedResult<VideoDto>> GetAllAsync(VideoQuery query, CancellationToken ct = default);
    Task<VideoDto> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<VideoDto> WatchAsync(Guid id, CancellationToken ct = default);
    Task<VideoDto> CreateAsync(SaveVideoRequest request, CancellationToken ct = default);
    Task<VideoDto> UpdateAsync(Guid id, SaveVideoRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}

internal sealed class VideoService(
    IVideoRepository videos,
    ICategoryRepository categories,
    IUnitOfWork uow,
    IValidator<SaveVideoRequest> validator) : IVideoService
{
    public Task<PagedResult<VideoDto>> GetPublishedAsync(VideoQuery query, CancellationToken ct = default)
        => Search(query, publishedOnly: true, ct);

    public Task<PagedResult<VideoDto>> GetAllAsync(VideoQuery query, CancellationToken ct = default)
        => Search(query, publishedOnly: false, ct);

    public async Task<VideoDto> GetByIdAsync(Guid id, CancellationToken ct = default)
        => ToDto(await Find(id, ct));

    public async Task<VideoDto> WatchAsync(Guid id, CancellationToken ct = default)
    {
        var video = await Find(id, ct);
        if (!video.IsPublished)
            throw new NotFoundException(nameof(Video), id);

        video.RegisterView();
        await uow.SaveChangesAsync(ct);
        return ToDto(video);
    }

    public async Task<VideoDto> CreateAsync(SaveVideoRequest request, CancellationToken ct = default)
    {
        await validator.EnsureValidAsync(request, ct);
        await EnsureCategoryExists(request.CategoryId, ct);

        var video = new Video(request.Title, request.VideoUrl, request.CategoryId, request.Description,
            request.ThumbnailUrl, request.DurationSeconds);
        if (request.IsPublished) video.Publish();

        videos.Add(video);
        await uow.SaveChangesAsync(ct);
        return ToDto(await Find(video.Id, ct));
    }

    public async Task<VideoDto> UpdateAsync(Guid id, SaveVideoRequest request, CancellationToken ct = default)
    {
        await validator.EnsureValidAsync(request, ct);
        var video = await Find(id, ct);
        await EnsureCategoryExists(request.CategoryId, ct);

        video.Update(request.Title, request.VideoUrl, request.CategoryId, request.Description,
            request.ThumbnailUrl, request.DurationSeconds);
        if (request.IsPublished) video.Publish(); else video.Unpublish();

        await uow.SaveChangesAsync(ct);
        return ToDto(await Find(id, ct));
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        videos.Remove(await Find(id, ct));
        await uow.SaveChangesAsync(ct);
    }

    private async Task<PagedResult<VideoDto>> Search(VideoQuery query, bool publishedOnly, CancellationToken ct)
    {
        var page = new PageRequest(query.Page, query.PageSize);
        var (items, total) = await videos.SearchAsync(
            new VideoFilter(page, publishedOnly, query.CategoryId, query.Search), ct);
        return new PagedResult<VideoDto>(items.Select(ToDto).ToList(), page.SafePage, page.SafePageSize, total);
    }

    private async Task EnsureCategoryExists(Guid categoryId, CancellationToken ct)
    {
        if (!await categories.ExistsAsync(categoryId, ct))
            throw new NotFoundException(nameof(Category), categoryId);
    }

    private async Task<Video> Find(Guid id, CancellationToken ct)
        => await videos.GetByIdAsync(id, ct) ?? throw new NotFoundException(nameof(Video), id);

    private static VideoDto ToDto(Video v) => new(
        v.Id, v.Title, v.Description, v.VideoUrl, v.ThumbnailUrl, v.DurationSeconds, v.IsPublished,
        v.ViewCount, v.CategoryId, v.Category?.Name ?? string.Empty, v.CreatedAt);
}
