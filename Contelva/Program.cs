using System;
using Contelva.Configuration;
using Contelva.Data;
using Serilog;
using Serilog.Events;
using Volo.Abp.Data;

namespace Contelva;

public class Program
{
    public async static Task<int> Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Async(c => c.File("Logs/logs.txt"))
            .WriteTo.Async(c => c.Console())
            .CreateBootstrapLogger();

        // https://www.npgsql.org/efcore/release-notes/6.0.html#opting-out-of-the-new-timestamp-mapping-logic
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        try
        {
            var builder = WebApplication.CreateBuilder(args);
            if (builder.Environment.IsDevelopment())
            {
                // Local secrets file. The other sources are added again so that they still win.
                builder.Configuration
                    .AddJsonFile("appsettings.secrets.json", optional: true)
                    .AddEnvironmentVariables()
                    .AddCommandLine(args);
            }

            var invalidSecrets = RequiredSecrets.FindInvalid(
                builder.Configuration, builder.Environment.IsDevelopment(), IsMigrateDatabase(args));
            if (invalidSecrets.Count > 0)
            {
                Log.Fatal("Missing or unsafe configuration: {Keys}. See README.md.", string.Join(", ", invalidSecrets));
                return 1;
            }

            builder.Host
                .UseAutofac()
                .UseSerilog((context, services, loggerConfiguration) =>
                {
                    if (IsMigrateDatabase(args))
                    {
                        loggerConfiguration
                            .MinimumLevel.Override("Volo.Abp", LogEventLevel.Warning)
                            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                            .WriteTo.Async(c => c.Console(standardErrorFromLevel: LogEventLevel.Error));
                    }
                    else
                    {
                        loggerConfiguration
                            .ReadFrom.Configuration(context.Configuration)
                            .ReadFrom.Services(services);
                    }
                });
            if (IsMigrateDatabase(args))
            {
                if (!builder.Environment.IsDevelopment() && TokenCertificate.CreateIfMissing(
                        builder.Configuration["AuthServer:CertificatePath"]!,
                        builder.Configuration[RequiredSecrets.CertificatePassPhrase]!))
                {
                    Log.Information("Created the token certificate.");
                }

                builder.Services.AddDataMigrationEnvironment();
            }
            await builder.AddApplicationAsync<ContelvaModule>();
            await using var app = builder.Build();
            await app.InitializeApplicationAsync();

            if (IsMigrateDatabase(args))
            {
                await app.Services.GetRequiredService<ContelvaDbMigrationService>().MigrateAsync();
                var previous = Console.ForegroundColor;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Migration completed.");
                Console.ForegroundColor = previous;
                return 0;
            }

            Log.Information("Starting Contelva.");
            await app.RunAsync();
            return 0;
        }
        catch (Exception ex)
        {
            if (ex is HostAbortedException)
            {
                throw;
            }

            Log.Fatal(ex, "Contelva terminated unexpectedly!");
            return 1;
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }

    private static bool IsMigrateDatabase(string[] args)
    {
        return args.Any(x => x.Contains("--migrate-database", StringComparison.OrdinalIgnoreCase));
    }
}
