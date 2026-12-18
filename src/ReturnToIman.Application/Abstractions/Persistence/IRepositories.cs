using ReturnToIman.Application.Common.Models;
using ReturnToIman.Domain.Common;
using ReturnToIman.Domain.Entities;
using ReturnToIman.Domain.Enums;

namespace ReturnToIman.Application.Abstractions.Persistence;

public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default);
    void Add(T entity);
    void Remove(T entity);
}

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}

public interface IUserRepository : IRepository<User>
{
    Task<bool> EmailExistsAsync(string email, Guid? excludeId = null, CancellationToken ct = default);
    Task<(IReadOnlyList<User> Items, int Total)> GetPagedAsync(PageRequest page, CancellationToken ct = default);
}

public interface ICategoryRepository : IRepository<Category>
{
    Task<Category?> GetBySlugAsync(string slug, CancellationToken ct = default);
    Task<bool> NameExistsAsync(string name, Guid? excludeId = null, CancellationToken ct = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken ct = default);
    Task<bool> HasContentAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<CategoryWithCounts>> GetAllWithCountsAsync(CancellationToken ct = default);
    Task<(int StoryCount, int VideoCount)> GetContentCountsAsync(Guid id, CancellationToken ct = default);
    Task<int> CountAsync(CancellationToken ct = default);
}

public record CategoryWithCounts(Category Category, int StoryCount, int VideoCount);

public record StoryFilter(
    PageRequest Page,
    StoryStatus? Status = null,
    Guid? CategoryId = null,
    string? Search = null);

public interface IStoryRepository : IRepository<Story>
{
    Task<Story?> GetBySlugAsync(string slug, CancellationToken ct = default);
    Task<(IReadOnlyList<Story> Items, int Total)> SearchAsync(StoryFilter filter, CancellationToken ct = default);
    Task<int> CountAsync(StoryStatus? status = null, CancellationToken ct = default);
    Task<long> TotalViewsAsync(CancellationToken ct = default);
}

public record VideoFilter(
    PageRequest Page,
    bool PublishedOnly = true,
    Guid? CategoryId = null,
    string? Search = null);

public interface IVideoRepository : IRepository<Video>
{
    Task<(IReadOnlyList<Video> Items, int Total)> SearchAsync(VideoFilter filter, CancellationToken ct = default);
    Task<int> CountAsync(bool publishedOnly = true, CancellationToken ct = default);
    Task<long> TotalViewsAsync(CancellationToken ct = default);
}
