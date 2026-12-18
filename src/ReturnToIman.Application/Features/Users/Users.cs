using FluentValidation;
using ReturnToIman.Application.Abstractions.Persistence;
using ReturnToIman.Application.Common;
using ReturnToIman.Application.Common.Exceptions;
using ReturnToIman.Application.Common.Models;
using ReturnToIman.Domain.Entities;

namespace ReturnToIman.Application.Features.Users;

public record UserDto(Guid Id, string Name, string Email, DateTime CreatedAt);
public record CreateUserRequest(string Name, string Email);
public record UpdateUserRequest(string Name, string Email);

public class CreateUserValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200);
    }
}

public class UpdateUserValidator : AbstractValidator<UpdateUserRequest>
{
    public UpdateUserValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200);
    }
}

public interface IUserService
{
    Task<PagedResult<UserDto>> GetPagedAsync(PageRequest page, CancellationToken ct = default);
    Task<UserDto> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken ct = default);
    Task<UserDto> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}

internal sealed class UserService(
    IUserRepository users,
    IUnitOfWork uow,
    IValidator<CreateUserRequest> createValidator,
    IValidator<UpdateUserRequest> updateValidator) : IUserService
{
    public async Task<PagedResult<UserDto>> GetPagedAsync(PageRequest page, CancellationToken ct = default)
    {
        var (items, total) = await users.GetPagedAsync(page, ct);
        return new PagedResult<UserDto>(items.Select(ToDto).ToList(), page.SafePage, page.SafePageSize, total);
    }

    public async Task<UserDto> GetByIdAsync(Guid id, CancellationToken ct = default)
        => ToDto(await Find(id, ct));

    public async Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken ct = default)
    {
        await createValidator.EnsureValidAsync(request, ct);
        if (await users.EmailExistsAsync(request.Email, null, ct))
            throw new ConflictException($"A user with email '{request.Email}' already exists.");

        var user = new User(request.Name, request.Email);
        users.Add(user);
        await uow.SaveChangesAsync(ct);
        return ToDto(user);
    }

    public async Task<UserDto> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken ct = default)
    {
        await updateValidator.EnsureValidAsync(request, ct);
        var user = await Find(id, ct);
        if (await users.EmailExistsAsync(request.Email, id, ct))
            throw new ConflictException($"A user with email '{request.Email}' already exists.");

        user.Rename(request.Name);
        user.ChangeEmail(request.Email);
        await uow.SaveChangesAsync(ct);
        return ToDto(user);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        users.Remove(await Find(id, ct));
        await uow.SaveChangesAsync(ct);
    }

    private async Task<User> Find(Guid id, CancellationToken ct)
        => await users.GetByIdAsync(id, ct) ?? throw new NotFoundException(nameof(User), id);

    private static UserDto ToDto(User u) => new(u.Id, u.Name, u.Email, u.CreatedAt);
}
