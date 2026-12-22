using Volo.Abp.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace Contelva.Data;

public class ContelvaDbSchemaMigrator : ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public ContelvaDbSchemaMigrator(
        IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        
        /* We intentionally resolving the ContelvaDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<ContelvaDbContext>()
            .Database
            .MigrateAsync();

    }
}
