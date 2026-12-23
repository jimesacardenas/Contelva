using System.ComponentModel.DataAnnotations;
using Contelva.Services;
using Contelva.Taxes.Engine;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Users;
using Volo.Abp.Validation;

namespace Contelva.Profiles;

[Authorize]
[Route("api/app/profiles")]
public class ProfileAppService(IRepository<TaxProfile, Guid> profiles) : ContelvaAppService
{
    [HttpGet("{year}")]
    public async Task<ProfileDto> GetAsync(int year)
    {
        CheckHasRules(year);

        var profile = await profiles.GetAsync(x => x.Year == year);

        return ObjectMapper.Map<TaxProfile, ProfileDto>(profile);
    }

    /// <summary>Creates the profile of the year, or replaces its data.</summary>
    [HttpPut("{year}")]
    public async Task<ProfileDto> UpdateAsync(int year, SaveProfileDto input)
    {
        CheckHasRules(year);

        if (input.ActivityStartDate > new DateOnly(year, 12, 31))
        {
            throw Invalid(nameof(input.ActivityStartDate), L["Profile:ActivityStartsLater", year]);
        }

        var previousYearIsHere = await profiles.AnyAsync(x => x.Year == year - 1);
        if (!previousYearIsHere && input.OpeningVatCredit is null)
        {
            throw Invalid(nameof(input.OpeningVatCredit), L["Profile:OpeningVatCreditRequired"]);
        }

        var existing = await profiles.FindAsync(x => x.Year == year);
        var profile = existing ?? new TaxProfile(GuidGenerator.Create(), CurrentUser.GetId(), year);

        profile.ActivityType = input.ActivityType!.Value;
        profile.ActivityStartDate = input.ActivityStartDate!.Value;
        profile.PreviousYearNetIncome = input.PreviousYearNetIncome!.Value;
        profile.PreviousYearWithheldPct =
            profile.ActivityType == ActivityType.Professional ? input.PreviousYearWithheldPct : null;
        // Not asked for once the previous year is here, so whatever was saved before stays.
        if (!previousYearIsHere)
        {
            profile.OpeningVatCredit = input.OpeningVatCredit;
        }

        profile.ReferenceTurnover = input.ReferenceTurnover!.Value;
        profile.ReferenceTaxBalance = input.ReferenceTaxBalance!.Value;
        profile.ReferenceInstalments = input.ReferenceInstalments!.Value;

        if (existing is null)
        {
            await InsertAsync(profile);
        }
        else
        {
            await profiles.UpdateAsync(profile, autoSave: true);
        }

        return ObjectMapper.Map<TaxProfile, ProfileDto>(profile);
    }

    private async Task InsertAsync(TaxProfile profile)
    {
        try
        {
            await profiles.InsertAsync(profile, autoSave: true);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            // Another request created the profile of this year in the meantime.
            throw new BusinessException(ProfileErrorCodes.ProfileSavedTwice, innerException: exception);
        }
    }

    private static void CheckHasRules(int year)
    {
        if (!TaxYears.HasRules(year))
        {
            throw new BusinessException(ProfileErrorCodes.UnsupportedTaxYear).WithData("Year", year);
        }
    }

    private static AbpValidationException Invalid(string member, string message) =>
        new([new ValidationResult(message, [member])]);
}
