using FluentValidation;

namespace ReturnToIman.Application.Common;

internal static class ValidationExtensions
{
    /// <summary>Validates and throws <see cref="ValidationException"/> (mapped to HTTP 400 by the API).</summary>
    public static Task EnsureValidAsync<T>(this IValidator<T> validator, T instance, CancellationToken ct)
        => validator.ValidateAndThrowAsync(instance, ct);
}
