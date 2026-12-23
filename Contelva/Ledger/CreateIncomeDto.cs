using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Contelva.Data;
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

    private static bool IsNotPlainText(char character) =>
        char.GetUnicodeCategory(character) is UnicodeCategory.Control or UnicodeCategory.Format
            or UnicodeCategory.LineSeparator or UnicodeCategory.ParagraphSeparator;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var localizer = validationContext.GetRequiredService<IStringLocalizer<ContelvaResource>>();

        foreach (var (name, text) in new[] { (nameof(Number), Number), (nameof(Customer), Customer) })
        {
            // PostgreSQL cannot store a null character. An invisible one would let a number be repeated.
            if (text?.Any(IsNotPlainText) == true)
            {
                yield return new(localizer["Income:ControlCharacters"], [name]);
            }
        }

        // Rejected rather than rounded: the saved base is the one of the invoice.
        if (Base is { } amount && !Money.IsValid(amount, 0.01m, Money.Max))
        {
            yield return new(localizer["Income:BaseOutOfRange", Money.Max], [nameof(Base)]);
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
