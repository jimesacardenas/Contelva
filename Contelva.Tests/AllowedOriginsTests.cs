using Contelva.Configuration;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Contelva.Tests;

public class AllowedOriginsTests
{
    [Theory]
    [InlineData("http://localhost:4200")]
    [InlineData("https://localhost")]
    public async Task Accepts_the_configured_origins(string origin) =>
        Assert.True(await IsAllowed("http://localhost:4200/, https://localhost", origin));

    [Theory]
    [InlineData("https://evil.example")]
    [InlineData("http://localhost:4201")]
    [InlineData("https://localhost:4200")]
    [InlineData("http://localhost:4200.evil.example")]
    [InlineData("null")]
    public async Task Rejects_any_other_origin(string origin) =>
        Assert.False(await IsAllowed("http://localhost:4200", origin));

    [Fact]
    public async Task Rejects_every_origin_when_none_is_configured() =>
        Assert.False(await IsAllowed(null, "http://localhost:4200"));

    private static async Task<bool> IsAllowed(string? configured, string origin)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection([new("App:CorsOrigins", configured)])
            .Build();
        await using var services = new ServiceCollection().AddLogging().AddAllowedOrigins(configuration).BuildServiceProvider();
        var context = new DefaultHttpContext();
        context.Request.Headers.Origin = origin;
        var policy = await services.GetRequiredService<ICorsPolicyProvider>().GetPolicyAsync(context, null);

        return services.GetRequiredService<ICorsService>().EvaluatePolicy(context, policy!).IsOriginAllowed;
    }
}
