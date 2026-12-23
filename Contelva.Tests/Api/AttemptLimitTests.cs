using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Contelva.Tests.Api;

[Collection(ApiCollection.Name)]
public class AttemptLimitTests(ContelvaApi api)
{
    private const int AllowedAttempts = 10;
    private const string Message = "Demasiados intentos. Espera un minuto y vuelve a intentarlo.";

    [Theory]
    [InlineData("/Account/Login")]
    [InlineData("/account/login/")]
    [InlineData("/Account/Register")]
    [InlineData("/api/account/login")]
    [InlineData("/api/account/check-password")]
    [InlineData("/api/account/register")]
    [InlineData("/api/account/send-password-reset-code")]
    public async Task Attempts_beyond_the_limit_get_429(string path)
    {
        var visitor = await VisitorWithoutAttemptsAsync(path);

        var response = await visitor.PostAsync(path, null);

        Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
        Assert.InRange(response.Headers.RetryAfter!.Delta!.Value.TotalSeconds, 1, 60);
    }

    [Fact]
    public async Task Another_visitor_is_not_affected()
    {
        await VisitorWithoutAttemptsAsync("/Account/Login");

        var response = await api.CreateAnonymousClient().PostAsync("/Account/Login", null);

        Assert.NotEqual(HttpStatusCode.TooManyRequests, response.StatusCode);
    }

    [Fact]
    public async Task Sign_in_and_registration_share_the_limit()
    {
        var visitor = await VisitorWithoutAttemptsAsync("/Account/Login");

        var response = await visitor.PostAsync("/api/account/register", null);

        Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
    }

    [Fact]
    public async Task Profile_changes_share_the_limit()
    {
        // They tell a taken email from a free one, just as registration does.
        var visitor = await VisitorWithoutAttemptsAsync("/Account/Login");

        var response = await visitor.PutAsync("/api/account/my-profile", null);

        Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
    }

    [Fact]
    public async Task Addresses_sent_by_the_client_are_ignored()
    {
        // Only the last address comes from the proxy.
        for (var attempt = 0; attempt < AllowedAttempts; attempt++)
        {
            await api.CreateAnonymousClient($"198.51.100.{attempt}, 203.0.113.7").PostAsync("/Account/Login", null);
        }

        var response = await api.CreateAnonymousClient("198.51.100.99, 203.0.113.7").PostAsync("/Account/Login", null);

        Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
    }

    [Fact]
    public async Task Everything_else_keeps_working()
    {
        var visitor = await VisitorWithoutAttemptsAsync("/Account/Login");

        Assert.Equal(HttpStatusCode.OK, (await visitor.GetAsync("/Account/Login")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await visitor.PostAsync("/connect/token", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await visitor.GetAsync("/api/identity/users")).StatusCode);
    }

    [Fact]
    public async Task Api_answer_uses_the_abp_error_format()
    {
        var visitor = await VisitorWithoutAttemptsAsync("/api/account/login");

        var response = await visitor.PostAsync("/api/account/login", null);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(Message, body.GetProperty("error").GetProperty("message").GetString());
    }

    [Fact]
    public async Task Page_answer_explains_it_and_links_back_to_the_form()
    {
        var visitor = await VisitorWithoutAttemptsAsync("/Account/Login");

        var response = await visitor.PostAsync("/Account/Login?ReturnUrl=%2Fa%22%3E%3Cscript%3E&x=1", null);

        var page = await response.Content.ReadAsStringAsync();
        Assert.Equal("text/html", response.Content.Headers.ContentType!.MediaType);
        Assert.Contains(Message, WebUtility.HtmlDecode(page));
        Assert.Contains("href=\"/Account/Login?ReturnUrl=%2Fa%22%3E%3Cscript%3E&amp;x=1\"", page);
        Assert.DoesNotContain("<script>", page);
        Assert.Contains("demo-notice", page);
    }

    private async Task<HttpClient> VisitorWithoutAttemptsAsync(string path)
    {
        var visitor = api.CreateAnonymousClient();
        for (var attempt = 0; attempt < AllowedAttempts; attempt++)
        {
            var response = await visitor.PostAsync(path, null);
            Assert.NotEqual(HttpStatusCode.TooManyRequests, response.StatusCode);
        }

        return visitor;
    }
}
