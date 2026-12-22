using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Contelva.Data;

public class ContelvaDbContextFactory : IDesignTimeDbContextFactory<ContelvaDbContext>
{
    public ContelvaDbContext CreateDbContext(string[] args)
    {
        ContelvaGlobalFeatureConfigurator.Configure();
        ContelvaModuleExtensionConfigurator.Configure();

        // https://www.npgsql.org/efcore/release-notes/6.0.html#opting-out-of-the-new-timestamp-mapping-logic
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        
        ContelvaEfCoreEntityExtensionMappings.Configure();
        var configuration = BuildConfiguration();

        var builder = new DbContextOptionsBuilder<ContelvaDbContext>()
            .UseNpgsql(configuration.GetConnectionString("Default"));

        return new ContelvaDbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.secrets.json", optional: true)
            .AddEnvironmentVariables();

        return builder.Build();
    }
}