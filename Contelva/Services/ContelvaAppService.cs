using Volo.Abp.Application.Services;
using Contelva.Localization;

namespace Contelva.Services;

/* Inherit your application services from this class. */
public abstract class ContelvaAppService : ApplicationService
{
    protected ContelvaAppService()
    {
        LocalizationResource = typeof(ContelvaResource);
    }
}