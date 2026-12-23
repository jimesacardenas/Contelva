using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Volo.Abp;
using Volo.Abp.Account;
using Volo.Abp.Account.Emailing;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Identity;

namespace Contelva.Accounts;

// ABP's controller already publishes this service. Without RemoteService it would get a second address.
[RemoteService(IsEnabled = false)]
[Dependency(ReplaceServices = true)]
[ExposeServices(typeof(IAccountAppService), typeof(AccountAppService))]
public class ContelvaAccountAppService(
    IdentityUserManager userManager,
    IIdentityRoleRepository roleRepository,
    IAccountEmailer accountEmailer,
    IdentitySecurityLogManager identitySecurityLogManager,
    IOptions<IdentityOptions> identityOptions)
    : AccountAppService(userManager, roleRepository, accountEmailer, identitySecurityLogManager, identityOptions)
{
    /// <summary>Always succeeds: ABP says that an email is unknown, and fails when it cannot send to a known one.</summary>
    public override async Task SendPasswordResetCodeAsync(SendPasswordResetCodeDto input)
    {
        if (await UserManager.FindByEmailAsync(input.Email) is not { } user)
        {
            return;
        }

        try
        {
            await base.SendPasswordResetCodeAsync(input);
        }
        catch (Exception exception)
        {
            Logger.LogError(exception, "Could not send the password reset email to user {UserId}.", user.Id);
        }
    }
}
