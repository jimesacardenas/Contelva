namespace Contelva.HealthChecks;

public static class HealthChecksBuilderExtensions
{
    private const string Path = "/health-status";

    public static void AddContelvaHealthChecks(this IServiceCollection services)
    {
        services.AddHealthChecks()
            .AddCheck<ContelvaDatabaseCheck>("Database", tags: ["database"]);

        // The default writer only returns the status, so failures do not expose connection details.
        services.Configure<AbpEndpointRouterOptions>(options =>
            options.EndpointConfigureActions.Add(context => context.Endpoints.MapHealthChecks(Path)));
    }
}
