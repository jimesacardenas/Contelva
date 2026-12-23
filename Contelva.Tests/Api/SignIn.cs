using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.WebUtilities;

namespace Contelva.Tests.Api;

/// <summary>Signs in as the web does: sign-in page, authorization code with PKCE, and access token.</summary>
public static partial class SignIn
{
    public const string ClientId = "Contelva_App";
    private const string RedirectUri = "http://localhost:4200";

    [GeneratedRegex("name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"")]
    private static partial Regex AntiforgeryField();

    /// <summary>A browser after the sign-in page: it holds the cookie, but no access token.</summary>
    public static async Task<HttpClient> InBrowserAsync(
        ContelvaApi api, string userName, string password = ContelvaApi.Password)
    {
        var browser = api.CreateAnonymousClient();
        var signedIn = await PostFormAsync(browser, "/Account/Login", LoginForm(userName, password));
        Assert.Equal(System.Net.HttpStatusCode.Redirect, signedIn.StatusCode);
        return browser;
    }

    public static Dictionary<string, string> LoginForm(string userName, string password) => new()
    {
        ["LoginInput.UserNameOrEmailAddress"] = userName,
        ["LoginInput.Password"] = password,
        ["Action"] = "Login",
    };

    public static Dictionary<string, string> RegisterForm(string userName, string email, string password) => new()
    {
        ["Input.UserName"] = userName,
        ["Input.EmailAddress"] = email,
        ["Input.Password"] = password,
    };

    /// <summary>Opens a page and submits its form.</summary>
    public static async Task<HttpResponseMessage> PostFormAsync(
        HttpClient browser, string path, Dictionary<string, string> fields)
    {
        var page = await browser.GetStringAsync(path);
        fields["__RequestVerificationToken"] = AntiforgeryField().Match(page).Groups[1].Value;
        return await browser.PostAsync(path, new FormUrlEncodedContent(fields));
    }

    public static async Task<HttpClient> WithTokenAsync(
        ContelvaApi api, string userName, string password = ContelvaApi.Password)
    {
        using var browser = await InBrowserAsync(api, userName, password);

        var verifier = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        var authorized = await browser.GetAsync(QueryHelpers.AddQueryString("/connect/authorize", new Dictionary<string, string?>
        {
            ["client_id"] = ClientId,
            ["response_type"] = "code",
            ["redirect_uri"] = RedirectUri,
            ["scope"] = "Contelva",
            ["code_challenge"] = WebEncoders.Base64UrlEncode(SHA256.HashData(Encoding.ASCII.GetBytes(verifier))),
            ["code_challenge_method"] = "S256",
        }));
        var code = QueryHelpers.ParseQuery(authorized.Headers.Location!.Query)["code"].Single();

        var answer = await browser.PostAsync("/connect/token", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["client_id"] = ClientId,
            ["grant_type"] = "authorization_code",
            ["code"] = code!,
            ["redirect_uri"] = RedirectUri,
            ["code_verifier"] = verifier,
        }));
        Assert.True(answer.IsSuccessStatusCode, await answer.Content.ReadAsStringAsync());
        var token = await answer.Content.ReadFromJsonAsync<JsonElement>();

        // A new client, so that only the token identifies the user, not the sign-in cookie.
        var client = api.CreateAnonymousClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token.GetProperty("access_token").GetString());
        return client;
    }
}
