using System.Security.Claims;
using ReturnToIman.Application.Abstractions.Identity;
using ReturnToIman.Domain.Enums;

namespace ReturnToIman.Api.Infrastructure;

// [কাজ ০-ক: ধাপ ৩/৬] আগের ধাপের চুক্তির আসল কাজ: রিকোয়েস্টের "আইডি কার্ড" (claims) পড়ে।
// কার্ড কে দিল তা এর জানার দরকার নেই। তাই পরে আসল লগইন এলেও এই ফাইল বদলাবে না।
// পরের ধাপ: TestLoginHandler.cs
/// <summary>Reads the current user from the request's claims, whichever login method put them there.</summary>
public sealed class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal? Principal => accessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated ?? false;

    // কার্ডে ঠিক Id থাকলে সেটা দাও, না থাকলে null (খালি)
    public Guid? Id => Guid.TryParse(Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    public UserRole? Role => Enum.TryParse<UserRole>(Principal?.FindFirstValue(ClaimTypes.Role), out var role) ? role : null;
}
