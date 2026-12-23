using Contelva.Taxes;
using Contelva.Taxes.Engine;
using Volo.Abp;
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

    /// <summary>A year without tax rules is rejected, whatever is asked about it.</summary>
    protected static void CheckHasRules(int year)
    {
        if (!TaxYears.HasRules(year))
        {
            throw new BusinessException(TaxErrorCodes.UnsupportedTaxYear).WithData("Year", year);
        }
    }
}