using System.Net.Http.Json;
using System.Text.Json;
using Contelva.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Testcontainers.PostgreSql;
using Volo.Abp.Identity;
using Volo.Abp.Uow;

namespace Contelva.Tests.Api;

/// <summary>
/// The real API, with its production settings, on a throwaway PostgreSQL. Needs Docker running.
/// Tests share one instance, so each test must create its own users.
/// </summary>
public sealed class ContelvaApi : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string Password = "Test-only-1";

    // Not "Development", so that the local secrets file is never read.
    private const string EnvironmentName = "Testing";

    private readonly PostgreSqlContainer _database = new PostgreSqlBuilder("postgres:18").Build();
    private readonly string _keysPath = Directory.CreateTempSubdirectory("contelva-tests-").FullName;

    private Dictionary<string, string> Settings => new()
    {
        [RequiredSecrets.ConnectionString] = _database.GetConnectionString(),
        [RequiredSecrets.EncryptionPassPhrase] = "test-only-encryption",
        [RequiredSecrets.CertificatePassPhrase] = "test-only-certificate",
        [RequiredSecrets.AdminPassword] = "Test-only-admin-1",
        ["AuthServer:CertificatePath"] = Path.Combine(_keysPath, "tokens.pfx"),
        ["DataProtection:KeysPath"] = _keysPath,
    };

    public async Task InitializeAsync()
    {
        await _database.StartAsync();

        // Same entry point as the "migrator" container.
        var arguments = Settings.Select(setting => $"--{setting.Key}={setting.Value}")
            .Append($"--environment={EnvironmentName}")
            .Append($"--contentRoot={RepositoryFolder.Find("Contelva")}")
            .Append("--migrate-database");
        Assert.Equal(0, await Program.Main([.. arguments]));
    }

    public async Task<HttpClient> SignInAsNewUserAsync() =>
        await SignIn.WithTokenAsync(this, await CreateUserAsync());

    public async Task<string> CreateUserAsync()
    {
        var userName = "user" + Guid.NewGuid().ToString("N");
        await using var scope = Services.CreateAsyncScope();
        using var work = scope.ServiceProvider.GetRequiredService<IUnitOfWorkManager>().Begin();
        var user = new IdentityUser(Guid.NewGuid(), userName, $"{userName}@example.com");
        var result = await scope.ServiceProvider.GetRequiredService<IdentityUserManager>().CreateAsync(user, Password);
        Assert.True(result.Succeeded, string.Join(", ", result.Errors.Select(error => error.Description)));
        await work.CompleteAsync();
        return userName;
    }

    public static async Task<Guid> UserIdAsync(HttpClient client)
    {
        var configuration = await client.GetFromJsonAsync<JsonElement>("/api/abp/application-configuration");
        return configuration.GetProperty("currentUser").GetProperty("id").GetGuid();
    }

    /// <summary>Runs SQL straight on the database, past the API and its filters.</summary>
    public async Task<object?> ScalarAsync(string sql, Guid userId)
    {
        await using var connection = new NpgsqlConnection(_database.GetConnectionString());
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("user", userId);
        return await command.ExecuteScalarAsync();
    }

    public HttpClient CreateAnonymousClient() => CreateClient(new WebApplicationFactoryClientOptions
    {
        AllowAutoRedirect = false,
        BaseAddress = new Uri("https://localhost"),
    });

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(EnvironmentName);
        foreach (var (key, value) in Settings)
        {
            builder.UseSetting(key, value);
        }
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        await _database.DisposeAsync();
        Directory.Delete(_keysPath, recursive: true);
    }
}

[CollectionDefinition(Name)]
public class ApiCollection : ICollectionFixture<ContelvaApi>
{
    public const string Name = "API";
}
