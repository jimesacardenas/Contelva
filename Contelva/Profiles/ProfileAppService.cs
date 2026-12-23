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
    /// <summary>The years that can be chosen: those with tax rules.</summary>
    [HttpGet("years")]
    public Task<IReadOnlyList<int>> GetYearsAsync() => Task.FromResult(TaxYears.WithRules);

    [HttpGet("{year}")]
    public async Task<ProfileDto> GetAsync(int year)
    {
        CheckHasRules(year);

        var profile = await profiles.GetAsync(x => x.Year == year);

        return ToDto(profile);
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

        // Before asking for anything else: an unsupported profile is not going to be saved.
        CheckIsSupported(year, input);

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

        return ToDto(profile);
    }

    private void CheckIsSupported(int year, SaveProfileDto input)
    {
        var cases = new SortedSet<UnsupportedCase>(input.UnsupportedCases ?? []);
        if (!Turnover.IsSupported(input.ReferenceTurnover!.Value, input.ActivityStartDate!.Value, year))
        {
            cases.Add(UnsupportedCase.TurnoverLimit);
        }

        if (cases.Count > 0)
        {
            throw new BusinessException(ProfileErrorCodes.UnsupportedCase)
                .WithData("Causes", string.Join("; ", cases.Select(x => L[$"UnsupportedCase:{x}"].Value)))
                // For the web, which lists them in its own panel.
                .WithData("CaseNames", string.Join(",", cases));
        }
    }

    private ProfileDto ToDto(TaxProfile profile)
    {
        var dto = ObjectMapper.Map<TaxProfile, ProfileDto>(profile);
        dto.Model130 = StatusOf(profile);

        return dto;
    }

    private static Model130Status StatusOf(TaxProfile profile) =>
        Model130Obligation.StatusOf(new Model130Facts(
            profile.Year,
            profile.ActivityType == ActivityType.Professional,
            profile.ActivityStartDate,
            profile.PreviousYearWithheldPct,
            profile.ReferenceTurnover,
            profile.ReferenceTaxBalance,
            profile.ReferenceInstalments));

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
