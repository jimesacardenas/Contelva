using Contelva.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Identity;

namespace Contelva.Data;

public class ContelvaDbMigrationService : ITransientDependency
{
    public ILogger<ContelvaDbMigrationService> Logger { get; set; }

    private readonly IDataSeeder _dataSeeder;
    private readonly ContelvaDbSchemaMigrator _dbSchemaMigrator;
    private readonly IConfiguration _configuration;

    public ContelvaDbMigrationService(
        IDataSeeder dataSeeder,
        ContelvaDbSchemaMigrator dbSchemaMigrator,
        IConfiguration configuration)
    {
        _dataSeeder = dataSeeder;
        _dbSchemaMigrator = dbSchemaMigrator;
        _configuration = configuration;

        Logger = NullLogger<ContelvaDbMigrationService>.Instance;
    }

    public async Task MigrateAsync()
    {
        Logger.LogInformation("Started database migrations...");

        await MigrateDatabaseSchemaAsync();
        await SeedDataAsync();

        Logger.LogInformation($"Successfully completed host database migrations.");
        Logger.LogInformation("You can safely end this process...");
    }

    private async Task MigrateDatabaseSchemaAsync()
    {
        await _dbSchemaMigrator.MigrateAsync();
    }

    private async Task SeedDataAsync()
    {
        await _dataSeeder.SeedAsync(new DataSeedContext()
            .WithProperty(IdentityDataSeedContributor.AdminEmailPropertyName, IdentityDataSeedContributor.AdminEmailDefaultValue)
            .WithProperty(IdentityDataSeedContributor.AdminPasswordPropertyName, _configuration[RequiredSecrets.AdminPassword])
        );
    }
}
