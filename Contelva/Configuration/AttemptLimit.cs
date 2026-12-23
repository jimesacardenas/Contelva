using System.Globalization;
using System.Text.Encodings.Web;
using System.Threading.RateLimiting;
using Contelva.Components;
using Contelva.Localization;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.Extensions.Localization;
using Volo.Abp.Http;

namespace Contelva.Configuration;

public static class AttemptLimit
{
    private const int AttemptsPerWindow = 10;
    private static readonly TimeSpan Window = TimeSpan.FromMinutes(1);

    /// <summary>
    /// Limits how often one address can submit the account forms (sign-in, registration, password and profile), on
    /// the pages and in the API. Behind Caddy the address is the one that Caddy reports: see compose.prod.yaml.
    /// </summary>
    public static IServiceCollection AddAttemptLimit(this IServiceCollection services) =>
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context => IsAttempt(context.Request)
                ? RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions { PermitLimit = AttemptsPerWindow, Window = Window })
                : RateLimitPartition.GetNoLimiter(""));
            options.OnRejected = async (rejected, cancellationToken) =>
            {
                var response = rejected.HttpContext.Response;
                if (rejected.Lease.TryGetMetadata(MetadataName.RetryAfter, out var wait))
                {
                    response.Headers.RetryAfter =
                        Math.Ceiling(wait.TotalSeconds).ToString(CultureInfo.InvariantCulture);
                }

                // Without a body, the error page would turn the 429 into a redirect.
                await WriteAnswerAsync(rejected.HttpContext, cancellationToken);
            };
        });

    private static bool IsAttempt(HttpRequest request) =>
        !HttpMethods.IsGet(request.Method) && !HttpMethods.IsHead(request.Method)
        && !HttpMethods.IsOptions(request.Method) && !HttpMethods.IsTrace(request.Method)
        && (request.Path.StartsWithSegments("/Account") || request.Path.StartsWithSegments("/api/account"));

    private static Task WriteAnswerAsync(HttpContext context, CancellationToken cancellationToken)
    {
        var texts = context.RequestServices.GetRequiredService<IStringLocalizer<ContelvaResource>>();
        if (ApiStatusCodes.IsApiCall(context))
        {
            context.Response.Headers[AbpHttpConsts.AbpErrorFormat] = "true";
            return context.Response.WriteAsJsonAsync(
                new RemoteServiceErrorResponse(new RemoteServiceErrorInfo(texts["TooManyAttempts"])), cancellationToken);
        }

        var form = context.Request.GetEncodedPathAndQuery();
        context.Response.ContentType = "text/html; charset=utf-8";
        return context.Response.WriteAsync(
            $$"""
            <!DOCTYPE html>
            <html lang="es">
            <head>
              <meta charset="utf-8">
              <meta name="viewport" content="width=device-width, initial-scale=1">
              <title>{{Encode(texts["AppName"])}}</title>
              <link rel="stylesheet" href="{{Encode(context.Request.PathBase)}}/global-styles.css">
              <style>
                body { margin: 0; padding: 3rem 1.5rem 5rem; background: var(--ct-brand); color: var(--ct-ink); font-family: 'Familjen Grotesk', system-ui, sans-serif; text-align: center; }
                h1 { font-size: 1.5rem; }
                a { color: var(--ct-ink); }
              </style>
            </head>
            <body>
              <main>
                <h1>{{Encode(texts["TooManyAttempts"])}}</h1>
                <p><a href="{{Encode(form)}}">{{Encode(texts["TooManyAttempts:Back"])}}</a></p>
              </main>
              {{DemoNoticeViewComponent.Html(texts)}}
            </body>
            </html>
            """, cancellationToken);
    }

    private static string Encode(string text) => HtmlEncoder.Default.Encode(text);
}
