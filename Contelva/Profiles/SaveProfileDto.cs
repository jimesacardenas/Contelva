using System.ComponentModel.DataAnnotations;
using Contelva.Localization;
using Microsoft.Extensions.Localization;

namespace Contelva.Profiles;

/// <summary>
/// Required values are nullable so that a missing one is rejected instead of being saved as zero.
/// The owner is never part of it.
/// </summary>
public class SaveProfileDto : IValidatableObject
{
    // The largest amount that fits in numeric(12,2).
    private const decimal MaxAmount = 9_999_999_999.99m;

    /// <summary>The unsupported situations the user declares. With any of them nothing is saved.</summary>
    public List<UnsupportedCase> UnsupportedCases { get; set; } = [];

    [Required]
    [EnumDataType(typeof(ActivityType))]
    public ActivityType? ActivityType { get; set; }

    [Required]
    public DateOnly? ActivityStartDate { get; set; }

    [Required]
    public decimal? PreviousYearNetIncome { get; set; }

    public decimal? PreviousYearWithheldPct { get; set; }

    public decimal? OpeningVatCredit { get; set; }

    [Required]
    public decimal? ReferenceTurnover { get; set; }

    [Required]
    public decimal? ReferenceTaxBalance { get; set; }

    [Required]
    public decimal? ReferenceInstalments { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var localizer = validationContext.GetRequiredService<IStringLocalizer<ContelvaResource>>();

        if (ActivityType == Profiles.ActivityType.Professional && PreviousYearWithheldPct is null)
        {
            yield return new(localizer["Profile:WithheldPctRequired"], [nameof(PreviousYearWithheldPct)]);
        }

        if (UnsupportedCases?.Any(x => !Enum.IsDefined(x)) == true)
        {
            yield return new(localizer["Profile:UnknownUnsupportedCase"], [nameof(UnsupportedCases)]);
        }

        (string Name, decimal? Value, decimal Min, decimal Max)[] numbers =
        [
            (nameof(PreviousYearNetIncome), PreviousYearNetIncome, -MaxAmount, MaxAmount),
            (nameof(PreviousYearWithheldPct), PreviousYearWithheldPct, 0, 100),
            (nameof(OpeningVatCredit), OpeningVatCredit, 0, MaxAmount),
            (nameof(ReferenceTurnover), ReferenceTurnover, 0, MaxAmount),
            (nameof(ReferenceTaxBalance), ReferenceTaxBalance, -MaxAmount, MaxAmount),
            (nameof(ReferenceInstalments), ReferenceInstalments, 0, MaxAmount),
        ];

        foreach (var (name, value, min, max) in numbers)
        {
            // Rejected rather than rounded: 69.995 % would become 70 % and change an obligation.
            if (value is { } number && (number < min || number > max || number != decimal.Round(number, 2)))
            {
                yield return new(localizer["Profile:NumberOutOfRange", min, max], [name]);
            }
        }
    }
}
