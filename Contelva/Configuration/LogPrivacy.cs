using Microsoft.Extensions.Options;
using Volo.Abp.Auditing;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Guids;
using Volo.Abp.Identity;
using Volo.Abp.SecurityLog;
using Volo.Abp.Uow;

namespace Contelva.Configuration;

/// <summary>
/// RNF-02: no emails in the audit log. The user stays identified by id. The user name goes because
/// it can be an email, and the errors because they quote what the user typed:
/// they are in the technical log, without emails. The address and the browser stay, to investigate attacks.
/// </summary>
public class AuditLogPrivacy : AuditLogContributor
{
    public override void PostContribute(AuditLogContributionContext context)
    {
        context.AuditInfo.UserName = null;
        if (context.AuditInfo.Url is { } url)
        {
            context.AuditInfo.Url = EmailMask.Apply(url);
        }

        // ABP has already read the status code from them.
        context.AuditInfo.Exceptions.Clear();
    }
}

/// <summary>RNF-02: the audit log does not keep the parameters of a call, because they hold what the user typed.</summary>
[Dependency(ReplaceServices = true)]
[ExposeServices(typeof(IAuditSerializer))]
public class NoAuditParameters : IAuditSerializer, ITransientDependency
{
    public string Serialize(object obj) => "{}";
}

/// <summary>RNF-02: ABP stores what was typed as user name, which can be an email or a misplaced password.</summary>
[Dependency(ReplaceServices = true)]
[ExposeServices(typeof(ISecurityLogStore))]
public class SecurityLogPrivacy(
    ILogger<IdentitySecurityLogStore> logger,
    IOptions<AbpSecurityLogOptions> options,
    IIdentitySecurityLogRepository repository,
    IGuidGenerator guidGenerator,
    IUnitOfWorkManager unitOfWorkManager)
    : IdentitySecurityLogStore(logger, options, repository, guidGenerator, unitOfWorkManager), ISecurityLogStore
{
    public new Task SaveAsync(SecurityLogInfo securityLogInfo)
    {
        securityLogInfo.UserName = null;
        return base.SaveAsync(securityLogInfo);
    }
}
