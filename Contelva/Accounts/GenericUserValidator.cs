using Contelva.Localization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Volo.Abp.Data;
using Volo.Abp.DistributedLocking;
using Volo.Abp.Identity;
using Volo.Abp.MultiTenancy;
using IdentityUser = Volo.Abp.Identity.IdentityUser;

namespace Contelva.Accounts;

/// <summary>
/// RF-01: gives one message for every problem with a user name or an email, without saying which one is taken.
/// ABP's own messages also contain the email, and end up in the logs.
/// </summary>
public class GenericUserValidator(
    IOptions<AbpMultiTenancyOptions> multiTenancyOptions,
    IAbpDistributedLock distributedLock,
    ICurrentTenant currentTenant,
    IDataFilter<IMultiTenant> tenantFilter,
    IIdentityUserRepository userRepository,
    IStringLocalizer<ContelvaResource> localizer)
    : AbpIdentityUserValidator(multiTenancyOptions, distributedLock, currentTenant, tenantFilter, userRepository)
{
    public override async Task<IdentityResult> ValidateAsync(UserManager<IdentityUser> manager, IdentityUser user) =>
        (await base.ValidateAsync(manager, user)).Succeeded
            ? IdentityResult.Success
            : IdentityResult.Failed(new IdentityError
            {
                Code = "InvalidUser",
                Description = localizer["InvalidUser"],
            });
}

public static class GenericUserValidatorExtensions
{
    public static IServiceCollection AddGenericUserValidator(this IServiceCollection services) =>
        services.RemoveAll<IUserValidator<IdentityUser>>()
            .AddScoped<IUserValidator<IdentityUser>, GenericUserValidator>();
}
