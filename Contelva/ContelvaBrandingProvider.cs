using Microsoft.Extensions.Localization;
using Contelva.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace Contelva;

[Dependency(ReplaceServices = true)]
public class ContelvaBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<ContelvaResource> _localizer;

    public ContelvaBrandingProvider(IStringLocalizer<ContelvaResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}