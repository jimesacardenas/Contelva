using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Contelva.Tests.Api;

[Collection(ApiCollection.Name)]
public class RegistrationTests(ContelvaApi api)
{
    private const string GenericMessage = "No se puede usar ese nombre de usuario o ese email.";

    [Fact]
    public async Task Api_answers_the_same_when_the_email_or_the_user_name_exists()
    {
        var existing = await api.CreateUserAsync();
        var email = $"{existing}@example.com";

        var takenEmail = await ErrorAsync(ContelvaApi.NewUserName(), email);
        var takenName = await ErrorAsync(existing, $"{ContelvaApi.NewUserName()}@example.com");
        var takenBoth = await ErrorAsync(existing, email);
        var emailAsName = await ErrorAsync(email, $"{ContelvaApi.NewUserName()}@example.com");

        Assert.StartsWith(GenericMessage, takenEmail);
        Assert.Equal([takenEmail, takenEmail, takenEmail], [takenName, takenBoth, emailAsName]);
    }

    [Fact]
    public async Task Page_shows_the_generic_message_when_the_email_exists()
    {
        var email = $"{await api.CreateUserAsync()}@example.com";

        var response = await SignIn.PostFormAsync(api.CreateAnonymousClient(), "/Account/Register", Form(ContelvaApi.NewUserName(), email));

        var page = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(GenericMessage, page);
        Assert.DoesNotContain($"'{email}'", page);
    }

    [Fact]
    public async Task New_users_can_still_register()
    {
        var name = ContelvaApi.NewUserName();
        var fromApi = await RegisterAsync(name, $"{name}@example.com");
        name = ContelvaApi.NewUserName();
        var fromPage = await SignIn.PostFormAsync(
            api.CreateAnonymousClient(), "/Account/Register", Form(name, $"{name}@example.com"));

        Assert.Equal(HttpStatusCode.OK, fromApi.StatusCode);
        Assert.Equal(HttpStatusCode.Redirect, fromPage.StatusCode);
    }

    [Fact]
    public async Task Weak_passwords_still_get_their_own_message()
    {
        var name = ContelvaApi.NewUserName();
        var response = await RegisterAsync(name, $"{name}@example.com", "abc");

        Assert.DoesNotContain(GenericMessage, await MessageAsync(response));
    }

    [Theory]
    [InlineData("MVC")]
    [InlineData("does-not-exist")]
    public async Task Password_reset_answers_the_same_for_known_and_unknown_emails(string appName)
    {
        // The tests have no mail server, so sending to a known email fails.
        foreach (var userName in new[] { await api.CreateUserAsync(), ContelvaApi.NewUserName() })
        {
            var email = $"{userName}@example.com";
            var fromApi = await api.CreateAnonymousClient().PostAsJsonAsync(
                "/api/account/send-password-reset-code", new { email, appName });
            var fromPage = await SignIn.PostFormAsync(
                api.CreateAnonymousClient(), "/Account/ForgotPassword", new() { ["Email"] = email });

            Assert.Equal(HttpStatusCode.NoContent, fromApi.StatusCode);
            Assert.Equal(HttpStatusCode.Redirect, fromPage.StatusCode);
            Assert.StartsWith("/Account/PasswordResetLinkSent", fromPage.Headers.Location!.ToString());
        }
    }

    [Fact]
    public async Task Account_service_is_not_published_twice()
    {
        var response = await api.CreateAnonymousClient().PostAsJsonAsync("/api/app/account/register", new { });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private static Dictionary<string, string> Form(string userName, string email) =>
        SignIn.RegisterForm(userName, email, ContelvaApi.Password);

    private Task<HttpResponseMessage> RegisterAsync(string userName, string emailAddress, string password = ContelvaApi.Password) =>
        api.CreateAnonymousClient().PostAsJsonAsync(
            "/api/account/register", new { userName, emailAddress, password, appName = "Angular" });

    private async Task<string> ErrorAsync(string userName, string email)
    {
        var response = await RegisterAsync(userName, email);
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        return await MessageAsync(response);
    }

    private static async Task<string> MessageAsync(HttpResponseMessage response) =>
        (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("error").GetProperty("message").GetString()!;
}
