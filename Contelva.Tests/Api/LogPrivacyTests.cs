using System.Net.Http.Json;

namespace Contelva.Tests.Api;

/// <summary>RNF-02: technical logs hold neither emails nor passwords.</summary>
[Collection(ApiCollection.Name)]
public class LogPrivacyTests(ContelvaApi api)
{
    [Fact]
    public async Task Emails_and_passwords_never_reach_the_logs()
    {
        // Each value is unique, so finding it means that this test leaked it.
        var id = Guid.NewGuid().ToString("N");
        var email = $"mail{id}@example.com";
        var unknownEmail = $"unknown{id}@example.com";
        // The API rejects passwords over 32 characters before checking them.
        var password = $"Secret-{id[..16]}";
        var wrongPassword = $"Wrong-{id[..16]}";

        await PostAsync("/api/account/register", new { userName = email, emailAddress = email, password, appName = "MVC" });
        await PostAsync("/api/account/register", new { userName = "user" + id, emailAddress = email, password, appName = "MVC" });
        await SubmitAsync("/Account/Register", SignIn.RegisterForm("user" + id, email, password));
        foreach (var (name, secret) in new[] { (email, password), (email, wrongPassword), (unknownEmail, password) })
        {
            await PostAsync("/api/account/login", new { userNameOrEmailAddress = name, password = secret });
            await SubmitAsync("/Account/Login", SignIn.LoginForm(name, secret));
            await api.CreateAnonymousClient().PostAsync("/connect/token", new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["client_id"] = SignIn.ClientId, ["grant_type"] = "password", ["username"] = name, ["password"] = secret,
            }));
        }

        await PostAsync("/api/account/send-password-reset-code", new { email = unknownEmail, appName = "MVC" });
        await PostAsync("/api/account/send-password-reset-code", new { email, appName = "MVC" });
        await api.CreateAnonymousClient().GetAsync($"/Account/Login?email={Uri.EscapeDataString(email)}");
        await api.CreateAnonymousClient().GetAsync($"/api/identity/users/by-email/{email}");

        // Emails where they do not belong.
        var admin = await SignIn.WithTokenAsync(api, "admin", ContelvaApi.AdminPassword);
        await admin.GetAsync($"/api/identity/users/{email}");
        var escaped = Uri.EscapeDataString(email);
        await api.CreateAnonymousClient().GetAsync($"/Account/Login?handler=ExternalLoginCallback&remoteError={escaped}");
        await api.CreateAnonymousClient().GetAsync(
            $"/connect/authorize?client_id={SignIn.ClientId}&response_type=code&redirect_uri=https://evil.example/{escaped}");
        await PostAsync("/api/account/send-password-reset-code", new { email, appName = email });

        // The profile form can also hit an email that is taken.
        var userName = await api.CreateUserAsync();
        var client = await SignIn.WithTokenAsync(api, userName);
        await client.PutAsJsonAsync("/api/account/my-profile", new { userName, email });
        await client.PutAsJsonAsync("/api/account/my-profile", new { userName = email, email });

        foreach (var value in new[] { email, unknownEmail, password, wrongPassword })
        {
            Assert.Empty(api.Log.EntriesWith(value));
            foreach (var table in new[] { "AbpAuditLogs", "AbpAuditLogActions", "AbpSecurityLogs" })
            {
                Assert.True(await api.CountRowsWithAsync(table, value) == 0, $"{table} contains {value}");
            }
        }

        // The failed request itself is still there.
        Assert.NotEqual(0, await api.CountRowsWithAsync("AbpAuditLogs", "/api/identity/users/***"));
    }

    [Fact]
    public async Task Audit_and_security_logs_still_identify_the_user()
    {
        var id = Guid.NewGuid();
        var userId = id.ToString();
        var name = await api.CreateUserAsync(id);

        var client = await SignIn.WithTokenAsync(api, name);
        await client.PutAsJsonAsync("/api/account/my-profile", new { userName = name, email = $"new{name}@example.com" });

        Assert.NotEqual(0, await api.CountRowsWithAsync("AbpSecurityLogs", userId));
        Assert.NotEqual(0, await api.CountRowsWithAsync("AbpAuditLogs", userId));
    }

    private Task PostAsync(string path, object body) => api.CreateAnonymousClient().PostAsJsonAsync(path, body);

    private Task SubmitAsync(string path, Dictionary<string, string> fields) =>
        SignIn.PostFormAsync(api.CreateAnonymousClient(), path, fields);
}
