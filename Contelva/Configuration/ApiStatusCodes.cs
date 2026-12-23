using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Volo.Abp.AspNetCore.Mvc.UI.Theme.Shared;

namespace Contelva.Configuration;

public static class ApiStatusCodes
{
    /// <summary>The sign-in cookie redirects by default. API calls get 401 or 403 instead; pages still redirect.</summary>
    public static IServiceCollection AddApiStatusCodes(this IServiceCollection services) =>
        services.ConfigureApplicationCookie(options =>
        {
            options.Events.OnRedirectToLogin =
                AnswerApiCalls(StatusCodes.Status401Unauthorized, options.Events.OnRedirectToLogin);
            options.Events.OnRedirectToAccessDenied =
                AnswerApiCalls(StatusCodes.Status403Forbidden, options.Events.OnRedirectToAccessDenied);
        });

    /// <summary>ABP's error page answers with a redirect, so API calls would lose their 401, 403 or 404.</summary>
    public static IApplicationBuilder UseErrorPageExceptForApi(this IApplicationBuilder app) =>
        app.UseWhen(context => !IsApiCall(context), pages => pages.UseErrorPage());

    private static bool IsApiCall(HttpContext context) => context.Request.Path.StartsWithSegments("/api");

    private static Func<RedirectContext<CookieAuthenticationOptions>, Task> AnswerApiCalls(
        int statusCode, Func<RedirectContext<CookieAuthenticationOptions>, Task> redirect) => context =>
    {
        if (!IsApiCall(context.HttpContext))
        {
            return redirect(context);
        }

        context.Response.StatusCode = statusCode;
        return Task.CompletedTask;
    };
}
