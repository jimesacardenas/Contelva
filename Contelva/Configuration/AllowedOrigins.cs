using Microsoft.AspNetCore.Cors;

namespace Contelva.Configuration;

public static class AllowedOrigins
{
    /// <summary>Lets only the origins listed in <c>App:CorsOrigins</c>, separated by commas, use the API from a browser.</summary>
    public static IServiceCollection AddAllowedOrigins(this IServiceCollection services, IConfiguration configuration)
    {
        var origins = (configuration["App:CorsOrigins"] ?? "")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(origin => origin.TrimEnd('/'))
            .ToArray();

        return services.AddCors(options => options.AddDefaultPolicy(policy => policy
            .WithOrigins(origins)
            .WithAbpExposedHeaders()
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()));
    }
}
