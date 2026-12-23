using System.Net.Http.Json;
using System.Text.Json;
using Contelva.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Serilog.Core;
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

    public const string AdminPassword = "Test-only-admin-1";

    // Not "Development", so that the local secrets file is never read.
    private const string EnvironmentName = "Testing";

    private readonly PostgreSqlContainer _database = new PostgreSqlBuilder("postgres:18").Build();
    private int _lastVisitor;
    private readonly string _keysPath = Directory.CreateTempSubdirectory("contelva-tests-").FullName;

    private Dictionary<string, string> Settings => new()
    {
        [RequiredSecrets.ConnectionString] = _database.GetConnectionString(),
        [RequiredSecrets.EncryptionPassPhrase] = "test-only-encryption",
        [RequiredSecrets.CertificatePassPhrase] = "test-only-certificate",
        [RequiredSecrets.AdminPassword] = AdminPassword,
        ["AuthServer:CertificatePath"] = Path.Combine(_keysPath, "tokens.pfx"),
        ["DataProtection:KeysPath"] = _keysPath,
        // As in compose.prod.yaml, where Caddy reports the address of the visitor.
        ["ForwardedHeaders_Enabled"] = "true",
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

    public static string NewUserName() => "user" + Guid.NewGuid().ToString("N");

    public async Task<string> CreateUserAsync(Guid? id = null)
    {
        var userName = NewUserName();
        await using var scope = Services.CreateAsyncScope();
        using var work = scope.ServiceProvider.GetRequiredService<IUnitOfWorkManager>().Begin();
        var user = new IdentityUser(id ?? Guid.NewGuid(), userName, $"{userName}@example.com");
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

    /// <summary>Inserts a copy of the user's row under another id, to check what the database rejects.</summary>
    public Task<object?> DuplicateRowAsync(string table, Guid userId) => ScalarAsync(
        $"""
        INSERT INTO "{table}"
        SELECT (jsonb_populate_record(r, jsonb_build_object('Id', gen_random_uuid()))).*
        FROM "{table}" r WHERE "UserId" = @user
        """,
        userId);

    /// <summary>Everything the API writes to its log, with the levels of appsettings.json.</summary>
    public LogRecorder Log { get; } = new();

    /// <summary>A visitor with an address of its own, so that tests do not use up each other's attempts.</summary>
    public HttpClient CreateAnonymousClient()
    {
        var visitor = Interlocked.Increment(ref _lastVisitor);
        return CreateAnonymousClient($"10.0.{visitor / 256}.{visitor % 256}");
    }

    public HttpClient CreateAnonymousClient(string forwardedFor)
    {
        var client = CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            BaseAddress = new Uri("https://localhost"),
        });
        client.DefaultRequestHeaders.Add("X-Forwarded-For", forwardedFor);
        return client;
    }

    /// <summary>Counts the rows of a table that contain a text in any column.</summary>
    public async Task<long> CountRowsWithAsync(string table, string text)
    {
        await using var connection = new NpgsqlConnection(_database.GetConnectionString());
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(
            $"""SELECT count(*) FROM "{table}" AS r WHERE strpos(lower(r::text), lower($1)) > 0""", connection);
        command.Parameters.AddWithValue(text);
        return (long)(await command.ExecuteScalarAsync())!;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(EnvironmentName);
        foreach (var (key, value) in Settings)
        {
            builder.UseSetting(key, value);
        }

        builder.ConfigureTestServices(services => services.AddSingleton<ILogEventSink>(Log));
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
