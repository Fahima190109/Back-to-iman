using Microsoft.AspNetCore.Mvc;
using ReturnToIman.Application.Abstractions.Identity;
using ReturnToIman.Domain.Enums;

namespace ReturnToIman.Api.Controllers;

public record MeResponse(bool IsAuthenticated, Guid? Id, UserRole? Role);

// [কাজ ০-ক: ধাপ ৫/৬] GET /api/me: "আমি কে?" জিজ্ঞেস করলে সার্ভার উত্তর দেয়।
// পরের ধাপ: Program.cs
[ApiController]
[Route("api/me")]
[Produces("application/json")]
public class MeController(ICurrentUser currentUser) : ControllerBase
{
    /// <summary>Tells the caller who the server thinks they are. Visitors get isAuthenticated = false.</summary>
    [HttpGet]
    public MeResponse Get() => new(currentUser.IsAuthenticated, currentUser.Id, currentUser.Role);
}
