using FluentValidation;
using ReturnToIman.Application.Abstractions.Persistence;
using ReturnToIman.Application.Common;
using ReturnToIman.Application.Common.Exceptions;
using ReturnToIman.Application.Common.Models;
using ReturnToIman.Domain.Entities;
using ReturnToIman.Domain.Enums;

namespace ReturnToIman.Application.Features.Stories;

public record StorySummaryDto(
    Guid Id, string Title, string Slug, string? Summary, string AuthorName,
    Guid CategoryId, string CategoryName, StoryStatus Status, int ViewCount,
    DateTime CreatedAt, DateTime? PublishedAt);

public record StoryDetailDto(
    Guid Id, string Title, string Slug, string? Summary, string Content, string AuthorName, Guid? AuthorId,
    Guid CategoryId, string CategoryName, StoryStatus Status, string? RejectionReason, int ViewCount,
    DateTime CreatedAt, DateTime? UpdatedAt, DateTime? PublishedAt);

/// <summary>"Share Your Story" submission.</summary>
public record SubmitStoryRequest(string Title, string Content, string AuthorName, Guid CategoryId, string? Summary, Guid? AuthorId);
public record UpdateStoryRequest(string Title, string Content, Guid CategoryId, string? Summary);
public record RejectStoryRequest(string Reason);

public record StoryQuery(
    int Page = 1, int PageSize = 10, Guid? CategoryId = null, string? Search = null, StoryStatus? Status = null);

public class SubmitStoryValidator : AbstractValidator<SubmitStoryRequest>
{
    public SubmitStoryValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Content).NotEmpty().MinimumLength(50).MaximumLength(50_000);
        RuleFor(x => x.Summary).MaximumLength(500);
        RuleFor(x => x.AuthorName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.CategoryId).NotEmpty();
    }
}

public class UpdateStoryValidator : AbstractValidator<UpdateStoryRequest>
{
    public UpdateStoryValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Content).NotEmpty().MinimumLength(50).MaximumLength(50_000);
        RuleFor(x => x.Summary).MaximumLength(500);
        RuleFor(x => x.CategoryId).NotEmpty();
    }
}

public class RejectStoryValidator : AbstractValidator<RejectStoryRequest>
{
    public RejectStoryValidator() => RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
}

public interface IStoryService
{
    /// <summary>Public listing: published stories only.</summary>
    Task<PagedResult<StorySummaryDto>> GetPublishedAsync(StoryQuery query, CancellationToken ct = default);
    /// <summary>Moderation listing: any status.</summary>
    Task<PagedResult<StorySummaryDto>> GetAllAsync(StoryQuery query, CancellationToken ct = default);
    Task<StoryDetailDto> GetByIdAsync(Guid id, CancellationToken ct = default);
    /// <summary>Gets a published story by slug and counts the view.</summary>
    Task<StoryDetailDto> ReadBySlugAsync(string slug, CancellationToken ct = default);
    Task<StoryDetailDto> SubmitAsync(SubmitStoryRequest request, CancellationToken ct = default);
    Task<StoryDetailDto> UpdateAsync(Guid id, UpdateStoryRequest request, CancellationToken ct = default);
    Task<StoryDetailDto> PublishAsync(Guid id, CancellationToken ct = default);
    Task<StoryDetailDto> RejectAsync(Guid id, RejectStoryRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}

internal sealed class StoryService(
    IStoryRepository stories,
    ICategoryRepository categories,
    IUserRepository users,
    IUnitOfWork uow,
    TimeProvider clock,
    IValidator<SubmitStoryRequest> submitValidator,
    IValidator<UpdateStoryRequest> updateValidator,
    IValidator<RejectStoryRequest> rejectValidator) : IStoryService
{
    public Task<PagedResult<StorySummaryDto>> GetPublishedAsync(StoryQuery query, CancellationToken ct = default)
        => Search(query with { Status = StoryStatus.Published }, ct);

    public Task<PagedResult<StorySummaryDto>> GetAllAsync(StoryQuery query, CancellationToken ct = default)
        => Search(query, ct);

    public async Task<StoryDetailDto> GetByIdAsync(Guid id, CancellationToken ct = default)
        => ToDetail(await Find(id, ct));

    public async Task<StoryDetailDto> ReadBySlugAsync(string slug, CancellationToken ct = default)
    {
        var story = await stories.GetBySlugAsync(slug, ct);
        if (story is null || story.Status != StoryStatus.Published)
            throw new NotFoundException(nameof(Story), slug);

        story.RegisterView();
        await uow.SaveChangesAsync(ct);
        return ToDetail(story);
    }

    // [রহিমের গল্প: ধাপ ২/৪] ম্যানেজার: যাচাই করে, তারপর কাকে কী করতে হবে বলে।
    // পরের ধাপ: Story.cs-এর constructor
    public async Task<StoryDetailDto> SubmitAsync(SubmitStoryRequest request, CancellationToken ct = default)
    {
        // লেখা ঠিক আছে? শিরোনাম থাকতে হবে, গল্প অন্তত ৫০ অক্ষরের
        await submitValidator.EnsureValidAsync(request, ct);
        await EnsureCategoryExists(request.CategoryId, ct);
        // লেখকের Id দেওয়া থাকলে দেখো সেই ইউজার সত্যিই আছে কি না
        if (request.AuthorId is { } authorId && await users.GetByIdAsync(authorId, ct) is null)
            throw new NotFoundException(nameof(User), authorId);

        // গল্প তৈরি করো (Story.cs-এর নিয়ম মেনে)
        var story = new Story(request.Title, request.Content, request.AuthorName, request.CategoryId,
            request.AuthorId, request.Summary);
        // Add = রাখার জন্য তৈরি করো, SaveChangesAsync = সত্যি সত্যি ডেটাবেসে রাখো
        stories.Add(story);
        await uow.SaveChangesAsync(ct);

        return ToDetail(await Find(story.Id, ct));
    }

    public async Task<StoryDetailDto> UpdateAsync(Guid id, UpdateStoryRequest request, CancellationToken ct = default)
    {
        await updateValidator.EnsureValidAsync(request, ct);
        var story = await Find(id, ct);
        await EnsureCategoryExists(request.CategoryId, ct);

        story.Edit(request.Title, request.Content, request.Summary, request.CategoryId);
        await uow.SaveChangesAsync(ct);
        return ToDetail(await Find(id, ct));
    }

    public async Task<StoryDetailDto> PublishAsync(Guid id, CancellationToken ct = default)
    {
        var story = await Find(id, ct);
        story.Publish(clock.GetUtcNow().UtcDateTime);
        await uow.SaveChangesAsync(ct);
        return ToDetail(story);
    }

    public async Task<StoryDetailDto> RejectAsync(Guid id, RejectStoryRequest request, CancellationToken ct = default)
    {
        await rejectValidator.EnsureValidAsync(request, ct);
        var story = await Find(id, ct);
        story.Reject(request.Reason);
        await uow.SaveChangesAsync(ct);
        return ToDetail(story);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        stories.Remove(await Find(id, ct));
        await uow.SaveChangesAsync(ct);
    }

    private async Task<PagedResult<StorySummaryDto>> Search(StoryQuery query, CancellationToken ct)
    {
        var page = new PageRequest(query.Page, query.PageSize);
        var (items, total) = await stories.SearchAsync(
            new StoryFilter(page, query.Status, query.CategoryId, query.Search), ct);
        return new PagedResult<StorySummaryDto>(items.Select(ToSummary).ToList(), page.SafePage, page.SafePageSize, total);
    }

    private async Task EnsureCategoryExists(Guid categoryId, CancellationToken ct)
    {
        if (!await categories.ExistsAsync(categoryId, ct))
            throw new NotFoundException(nameof(Category), categoryId);
    }

    private async Task<Story> Find(Guid id, CancellationToken ct)
        => await stories.GetByIdAsync(id, ct) ?? throw new NotFoundException(nameof(Story), id);

    private static StorySummaryDto ToSummary(Story s) => new(
        s.Id, s.Title, s.Slug, s.Summary, s.AuthorName, s.CategoryId, s.Category?.Name ?? string.Empty,
        s.Status, s.ViewCount, s.CreatedAt, s.PublishedAt);

    private static StoryDetailDto ToDetail(Story s) => new(
        s.Id, s.Title, s.Slug, s.Summary, s.Content, s.AuthorName, s.AuthorId, s.CategoryId,
        s.Category?.Name ?? string.Empty, s.Status, s.RejectionReason, s.ViewCount,
        s.CreatedAt, s.UpdatedAt, s.PublishedAt);
}
