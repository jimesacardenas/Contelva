using System.ComponentModel.DataAnnotations;
using Contelva.Localization;
using Microsoft.Extensions.Localization;

namespace Contelva.Ledger;

/// <summary>
/// Required values are nullable so that a missing one is rejected instead of being saved as zero.
/// The owner, the calculated amounts and the origin are never part of it.
/// </summary>
public class CreateIncomeDto : IValidatableObject
{
    // 0 is not rejected here: it gets its own answer, which explains why.
    private static readonly decimal[] VatRates = [0, 4, 10, 21];

    private static readonly decimal[] WithholdingRates = [0, 7, 15, 19];

    private string? _number;
    private string? _customer;

    [Required]
    [StringLength(Income.MaxNumberLength)]
    public string? Number
    {
        get => _number;
        set => _number = value?.Trim();
    }

    [Required]
    [StringLength(Income.MaxCustomerLength)]
    public string? Customer
    {
        get => _customer;
        set => _customer = value?.Trim();
    }

    [Required]
    public DateOnly? IssueDate { get; set; }

    public DateOnly? OperationDate { get; set; }

    [Required]
    public decimal? Base { get; set; }

    [Required]
    public decimal? VatRate { get; set; }

    [Required]
    public decimal? WithholdingRate { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var localizer = validationContext.GetRequiredService<IStringLocalizer<ContelvaResource>>();

        foreach (var result in LedgerValidation.PlainTexts(localizer, (nameof(Number), Number), (nameof(Customer), Customer))
                     .Concat(LedgerValidation.Base(localizer, nameof(Base), Base)))
        {
            yield return result;
        }

        if (VatRate is { } vatRate && !VatRates.Contains(vatRate))
        {
            yield return new(localizer["Income:UnknownVatRate"], [nameof(VatRate)]);
        }

        if (WithholdingRate is { } withholdingRate && !WithholdingRates.Contains(withholdingRate))
        {
            yield return new(localizer["Income:UnknownWithholdingRate"], [nameof(WithholdingRate)]);
        }
    }
}
