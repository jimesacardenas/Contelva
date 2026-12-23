using System.ComponentModel.DataAnnotations;
using Contelva.Data;
using Contelva.Localization;
using Microsoft.Extensions.Localization;

namespace Contelva.Ledger;

/// <summary>
/// Required values are nullable so that a missing one is rejected instead of being saved as zero.
/// The owner and the origin are never part of it.
/// </summary>
public class CreateExpenseDto : IValidatableObject
{
    private string? _supplier;
    private string? _concept;

    [Required]
    [StringLength(Expense.MaxSupplierLength)]
    public string? Supplier
    {
        get => _supplier;
        set => _supplier = value?.Trim();
    }

    [Required]
    public DateOnly? Date { get; set; }

    [Required]
    [StringLength(Expense.MaxConceptLength)]
    public string? Concept
    {
        get => _concept;
        set => _concept = value?.Trim();
    }

    [Required]
    public decimal? Base { get; set; }

    /// <summary>As printed on the receipt, so it is not checked against the base.</summary>
    [Required]
    public decimal? VatAmount { get; set; }

    /// <summary>100 when it is not sent.</summary>
    public decimal? VatDeductiblePct { get; set; }

    /// <summary>100 when it is not sent.</summary>
    public decimal? IncomeTaxDeductiblePct { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var localizer = validationContext.GetRequiredService<IStringLocalizer<ContelvaResource>>();

        foreach (var (name, text) in new[] { (nameof(Supplier), Supplier), (nameof(Concept), Concept) })
        {
            if (!PlainText.IsValid(text))
            {
                yield return new(localizer["Ledger:ControlCharacters"], [name]);
            }
        }

        // Rejected rather than rounded: the saved amounts are the ones of the receipt.
        if (Base is { } amount && !Money.IsValid(amount, 0.01m, Money.Max))
        {
            yield return new(localizer["Ledger:BaseOutOfRange", Money.Max], [nameof(Base)]);
        }

        if (VatAmount is { } vatAmount && !Money.IsValid(vatAmount, 0, Money.Max))
        {
            yield return new(localizer["Expense:VatAmountOutOfRange", Money.Max], [nameof(VatAmount)]);
        }

        foreach (var (name, percentage) in new[]
                 {
                     (nameof(VatDeductiblePct), VatDeductiblePct),
                     (nameof(IncomeTaxDeductiblePct), IncomeTaxDeductiblePct),
                 })
        {
            if (percentage is { } value && !Money.IsValid(value, 0, 100))
            {
                yield return new(localizer["Expense:PercentageOutOfRange"], [name]);
            }
        }
    }
}
