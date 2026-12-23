using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Contelva.Tests.Api;

[Collection(ApiCollection.Name)]
public class AuthorizationTests(ContelvaApi api)
{
    private const string ProtectedEndpoint = "/api/identity/users";

    [Fact]
    public async Task Api_call_without_session_returns_401()
    {
        var response = await api.CreateAnonymousClient().GetAsync(ProtectedEndpoint);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Null(response.Headers.Location);
    }

    [Fact]
    public async Task Api_call_with_an_invalid_token_returns_401()
    {
        var client = api.CreateAnonymousClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer", "not-a-token");

        var response = await client.GetAsync(ProtectedEndpoint);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Api_call_without_permission_returns_403()
    {
        var client = await api.SignInAsNewUserAsync();

        var response = await client.GetAsync(ProtectedEndpoint);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Api_call_with_the_sign_in_cookie_and_without_permission_returns_403()
    {
        var browser = await SignIn.InBrowserAsync(api, await api.CreateUserAsync(), ContelvaApi.Password);

        var response = await browser.GetAsync(ProtectedEndpoint);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Theory]
    [InlineData("/api/does-not-exist", HttpStatusCode.NotFound)]
    [InlineData("/does-not-exist", HttpStatusCode.Redirect)]
    public async Task Only_pages_use_the_error_page(string path, HttpStatusCode expected)
    {
        var response = await api.CreateAnonymousClient().GetAsync(path);

        Assert.Equal(expected, response.StatusCode);
    }

    [Fact]
    public async Task Page_without_session_still_redirects_to_sign_in()
    {
        var response = await api.CreateAnonymousClient().GetAsync("/Account/Manage");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/Account/Login", response.Headers.Location!.ToString());
    }

    [Fact]
    public async Task Each_client_acts_as_its_own_user()
    {
        var ana = await UserIdAsync(await api.SignInAsNewUserAsync());
        var luis = await UserIdAsync(await api.SignInAsNewUserAsync());

        Assert.NotEqual(ana, luis);
    }

    private static async Task<Guid> UserIdAsync(HttpClient client)
    {
        var configuration = await client.GetFromJsonAsync<JsonElement>("/api/abp/application-configuration");
        return configuration.GetProperty("currentUser").GetProperty("id").GetGuid();
    }
}
