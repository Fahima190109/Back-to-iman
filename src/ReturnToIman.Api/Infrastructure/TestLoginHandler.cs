using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using ReturnToIman.Domain.Enums;

namespace ReturnToIman.Api.Infrastructure;

// [কাজ ০-ক: ধাপ ৪/৬] নকল আইডি কার্ড দেওয়ার মেশিন, শুধু অনুশীলনের জন্য।
// X-Test-Role: Admin লিখে পাঠালে অ্যাডমিন ধরে নেয়, পাসওয়ার্ড লাগে না। তাই আসল সাইটে এটা বন্ধ থাকে।
// পরের ধাপ: MeController.cs
/// <summary>
/// DEVELOPMENT ONLY. Signs the caller in as the role named in the X-Test-Role header, without a password.
/// Program.cs must never register it outside Development.
/// </summary>
public sealed class TestLoginHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "TestLogin";
    public const string RoleHeader = "X-Test-Role";

    // Fixed ids, so the same role is always the same person.
    private static readonly Dictionary<string, (UserRole Role, string Id)> TestUsers =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["Member"] = (UserRole.Member, "11111111-1111-1111-1111-111111111111"),
            ["Moderator"] = (UserRole.Moderator, "22222222-2222-2222-2222-222222222222"),
            ["Admin"] = (UserRole.Admin, "33333333-3333-3333-3333-333333333333")
        };

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var header = Request.Headers[RoleHeader].ToString();
        // হেডার না থাকলে কার্ড দিও না, সে ভিজিটর
        if (string.IsNullOrWhiteSpace(header))
            return Task.FromResult(AuthenticateResult.NoResult()); // no header: a visitor

        // অচেনা পদ (যেমন King) হলে বাতিল
        if (!TestUsers.TryGetValue(header.Trim(), out var user))
            return Task.FromResult(AuthenticateResult.Fail($"Unknown test role '{header}'."));

        // কার্ড বানাও: তাতে Id আর পদ লেখা থাকবে
        var identity = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        ], SchemeName);

        return Task.FromResult(AuthenticateResult.Success(
            new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName)));
    }
}
