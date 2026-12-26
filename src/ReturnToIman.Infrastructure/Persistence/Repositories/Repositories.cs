using Microsoft.EntityFrameworkCore;
using ReturnToIman.Application.Abstractions.Persistence;
using ReturnToIman.Application.Common.Models;
using ReturnToIman.Domain.Common;
using ReturnToIman.Domain.Entities;
using ReturnToIman.Domain.Enums;

namespace ReturnToIman.Infrastructure.Persistence.Repositories;

internal abstract class Repository<T>(AppDbContext db) : IRepository<T> where T : BaseEntity
{
    protected AppDbContext Db { get; } = db;

    public virtual Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => Db.Set<T>().FirstOrDefaultAsync(e => e.Id == id, ct);

    // [রহিমের গল্প: ধাপ ৪/৪] স্টোরকিপার: ডেটাবেসের তালিকায় যোগ করে।
    // T মানে যেকোনো জিনিস; এখানে T = Story
    public void Add(T entity) => Db.Set<T>().Add(entity);
    public void Remove(T entity) => Db.Set<T>().Remove(entity);
}

internal sealed class UserRepository(AppDbContext db) : Repository<User>(db), IUserRepository
{
    public Task<bool> EmailExistsAsync(string email, Guid? excludeId = null, CancellationToken ct = default)
    {
        var normalized = email.Trim().ToLowerInvariant();
        return Db.Users.AnyAsync(u => u.Email == normalized && (excludeId == null || u.Id != excludeId), ct);
    }

    public async Task<(IReadOnlyList<User> Items, int Total)> GetPagedAsync(PageRequest page, CancellationToken ct = default)
    {
        var query = Db.Users.AsNoTracking().OrderBy(u => u.Name);
        var total = await query.CountAsync(ct);
        var items = await query.Skip(page.Skip).Take(page.SafePageSize).ToListAsync(ct);
        return (items, total);
    }
}

internal sealed class CategoryRepository(AppDbContext db) : Repository<Category>(db), ICategoryRepository
{
    public Task<Category?> GetBySlugAsync(string slug, CancellationToken ct = default)
        => Db.Categories.FirstOrDefaultAsync(c => c.Slug == slug, ct);

    public Task<bool> NameExistsAsync(string name, Guid? excludeId = null, CancellationToken ct = default)
    {
        var normalized = name.Trim().ToLower();
        return Db.Categories.AnyAsync(c => c.Name.ToLower() == normalized && (excludeId == null || c.Id != excludeId), ct);
    }

    public Task<bool> ExistsAsync(Guid id, CancellationToken ct = default)
        => Db.Categories.AnyAsync(c => c.Id == id, ct);

    public async Task<bool> HasContentAsync(Guid id, CancellationToken ct = default)
        => await Db.Stories.AnyAsync(s => s.CategoryId == id, ct) || await Db.Videos.AnyAsync(v => v.CategoryId == id, ct);

    public async Task<IReadOnlyList<CategoryWithCounts>> GetAllWithCountsAsync(CancellationToken ct = default)
    {
        var rows = await Db.Categories.AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new
            {
                Category = c,
                Stories = c.Stories.Count(s => s.Status == StoryStatus.Published),
                Videos = c.Videos.Count(v => v.IsPublished)
            })
            .ToListAsync(ct);

        return rows.Select(r => new CategoryWithCounts(r.Category, r.Stories, r.Videos)).ToList();
    }

    public async Task<(int StoryCount, int VideoCount)> GetContentCountsAsync(Guid id, CancellationToken ct = default)
    {
        var stories = await Db.Stories.CountAsync(s => s.CategoryId == id && s.Status == StoryStatus.Published, ct);
        var videos = await Db.Videos.CountAsync(v => v.CategoryId == id && v.IsPublished, ct);
        return (stories, videos);
    }

    public Task<int> CountAsync(CancellationToken ct = default) => Db.Categories.CountAsync(ct);
}

internal sealed class StoryRepository(AppDbContext db) : Repository<Story>(db), IStoryRepository
{
    public override Task<Story?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => Db.Stories.Include(s => s.Category).FirstOrDefaultAsync(s => s.Id == id, ct);

    public Task<Story?> GetBySlugAsync(string slug, CancellationToken ct = default)
        => Db.Stories.Include(s => s.Category).FirstOrDefaultAsync(s => s.Slug == slug, ct);

    public async Task<(IReadOnlyList<Story> Items, int Total)> SearchAsync(StoryFilter filter, CancellationToken ct = default)
    {
        var query = Db.Stories.AsNoTracking().Include(s => s.Category).AsQueryable();

        if (filter.Status is { } status)
            query = query.Where(s => s.Status == status);
        if (filter.CategoryId is { } categoryId)
            query = query.Where(s => s.CategoryId == categoryId);
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim().ToLower();
            query = query.Where(s => s.Title.ToLower().Contains(term)
                                     || (s.Summary != null && s.Summary.ToLower().Contains(term))
                                     || s.AuthorName.ToLower().Contains(term));
        }

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(s => s.PublishedAt ?? s.CreatedAt)
            .Skip(filter.Page.Skip)
            .Take(filter.Page.SafePageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public Task<int> CountAsync(StoryStatus? status = null, CancellationToken ct = default)
        => status is null ? Db.Stories.CountAsync(ct) : Db.Stories.CountAsync(s => s.Status == status, ct);

    public async Task<long> TotalViewsAsync(CancellationToken ct = default)
        => await Db.Stories.SumAsync(s => (long)s.ViewCount, ct);
}

internal sealed class VideoRepository(AppDbContext db) : Repository<Video>(db), IVideoRepository
{
    public override Task<Video?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => Db.Videos.Include(v => v.Category).FirstOrDefaultAsync(v => v.Id == id, ct);

    public async Task<(IReadOnlyList<Video> Items, int Total)> SearchAsync(VideoFilter filter, CancellationToken ct = default)
    {
        var query = Db.Videos.AsNoTracking().Include(v => v.Category).AsQueryable();

        if (filter.PublishedOnly)
            query = query.Where(v => v.IsPublished);
        if (filter.CategoryId is { } categoryId)
            query = query.Where(v => v.CategoryId == categoryId);
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim().ToLower();
            query = query.Where(v => v.Title.ToLower().Contains(term)
                                     || (v.Description != null && v.Description.ToLower().Contains(term)));
        }

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(v => v.CreatedAt)
            .Skip(filter.Page.Skip)
            .Take(filter.Page.SafePageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public Task<int> CountAsync(bool publishedOnly = true, CancellationToken ct = default)
        => publishedOnly ? Db.Videos.CountAsync(v => v.IsPublished, ct) : Db.Videos.CountAsync(ct);

    public async Task<long> TotalViewsAsync(CancellationToken ct = default)
        => await Db.Videos.SumAsync(v => (long)v.ViewCount, ct);
}
