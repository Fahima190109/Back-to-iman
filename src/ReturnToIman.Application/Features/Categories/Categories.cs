using FluentValidation;
using ReturnToIman.Application.Abstractions.Persistence;
using ReturnToIman.Application.Common;
using ReturnToIman.Application.Common.Exceptions;
using ReturnToIman.Domain.Entities;

namespace ReturnToIman.Application.Features.Categories;

public record CategoryDto(Guid Id, string Name, string Slug, string? Icon, string? Description, int StoryCount, int VideoCount);
public record SaveCategoryRequest(string Name, string? Icon, string? Description);

public class SaveCategoryValidator : AbstractValidator<SaveCategoryRequest>
{
    public SaveCategoryValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Icon).MaximumLength(20);
        RuleFor(x => x.Description).MaximumLength(500);
    }
}

public interface ICategoryService
{
    Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken ct = default);
    Task<CategoryDto> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<CategoryDto> GetBySlugAsync(string slug, CancellationToken ct = default);
    Task<CategoryDto> CreateAsync(SaveCategoryRequest request, CancellationToken ct = default);
    Task<CategoryDto> UpdateAsync(Guid id, SaveCategoryRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}

internal sealed class CategoryService(
    ICategoryRepository categories,
    IUnitOfWork uow,
    IValidator<SaveCategoryRequest> validator) : ICategoryService
{
    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken ct = default)
    {
        var all = await categories.GetAllWithCountsAsync(ct);
        return all.Select(c => ToDto(c.Category, c.StoryCount, c.VideoCount)).ToList();
    }

    public async Task<CategoryDto> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await WithCounts(await Find(id, ct), ct);

    public async Task<CategoryDto> GetBySlugAsync(string slug, CancellationToken ct = default)
    {
        var category = await categories.GetBySlugAsync(slug, ct)
                       ?? throw new NotFoundException(nameof(Category), slug);
        return await WithCounts(category, ct);
    }

    public async Task<CategoryDto> CreateAsync(SaveCategoryRequest request, CancellationToken ct = default)
    {
        await validator.EnsureValidAsync(request, ct);
        if (await categories.NameExistsAsync(request.Name, null, ct))
            throw new ConflictException($"Category '{request.Name}' already exists.");

        var category = new Category(request.Name, request.Icon, request.Description);
        categories.Add(category);
        await uow.SaveChangesAsync(ct);
        return ToDto(category, 0, 0);
    }

    public async Task<CategoryDto> UpdateAsync(Guid id, SaveCategoryRequest request, CancellationToken ct = default)
    {
        await validator.EnsureValidAsync(request, ct);
        var category = await Find(id, ct);
        if (await categories.NameExistsAsync(request.Name, id, ct))
            throw new ConflictException($"Category '{request.Name}' already exists.");

        category.Update(request.Name, request.Icon, request.Description);
        await uow.SaveChangesAsync(ct);
        return await WithCounts(category, ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var category = await Find(id, ct);
        if (await categories.HasContentAsync(id, ct))
            throw new ConflictException("Category still has stories or videos and cannot be deleted.");

        categories.Remove(category);
        await uow.SaveChangesAsync(ct);
    }

    private async Task<Category> Find(Guid id, CancellationToken ct)
        => await categories.GetByIdAsync(id, ct) ?? throw new NotFoundException(nameof(Category), id);

    private async Task<CategoryDto> WithCounts(Category category, CancellationToken ct)
    {
        var (stories, videos) = await categories.GetContentCountsAsync(category.Id, ct);
        return ToDto(category, stories, videos);
    }

    private static CategoryDto ToDto(Category c, int stories, int videos)
        => new(c.Id, c.Name, c.Slug, c.Icon, c.Description, stories, videos);
}
