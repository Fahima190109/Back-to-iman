using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using ReturnToIman.Api.Infrastructure;
using ReturnToIman.Domain.Enums;

namespace ReturnToIman.UnitTests.Api;

// [কাজ ০-ক: পরীক্ষা] ঠিক পদ দিলে চেনে, ভুল বা খালি দিলে ভিজিটর ধরে কি না তা দেখে।
public class TestLoginTests
{
    [Theory]
    [InlineData("Member", UserRole.Member)]
    [InlineData("moderator", UserRole.Moderator)]
    [InlineData("Admin", UserRole.Admin)]
    public async Task Role_header_signs_in_as_that_role(string header, UserRole expected)
    {
        var user = await SignIn(header);

        Assert.True(user.IsAuthenticated);
        Assert.Equal(expected, user.Role);
        Assert.NotNull(user.Id);
    }

    [Theory]
    [InlineData(null)]      // no header
    [InlineData("King")]    // unknown role
    [InlineData("2")]       // the number behind Admin must not work
    public async Task Anything_else_stays_a_visitor(string? header)
    {
        var user = await SignIn(header);

        Assert.False(user.IsAuthenticated);
        Assert.Null(user.Role);
        Assert.Null(user.Id);
    }

    [Fact]
    public async Task Same_role_is_always_the_same_person()
    {
        Assert.Equal((await SignIn("Member")).Id, (await SignIn("Member")).Id);
        Assert.NotEqual((await SignIn("Member")).Id, (await SignIn("Admin")).Id);
    }

    private static async Task<CurrentUser> SignIn(string? roleHeader)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAuthentication()
            .AddScheme<AuthenticationSchemeOptions, TestLoginHandler>(TestLoginHandler.SchemeName, null);

        await using var provider = services.BuildServiceProvider();
        var context = new DefaultHttpContext { RequestServices = provider };
        if (roleHeader is not null)
            context.Request.Headers[TestLoginHandler.RoleHeader] = roleHeader;

        var result = await context.AuthenticateAsync(TestLoginHandler.SchemeName);
        if (result.Succeeded)
            context.User = result.Principal;

        return new CurrentUser(new StubAccessor { HttpContext = context });
    }

    // The real HttpContextAccessor is AsyncLocal: its value would be lost when SignIn returns.
    private sealed class StubAccessor : IHttpContextAccessor
    {
        public HttpContext? HttpContext { get; set; }
    }
}
