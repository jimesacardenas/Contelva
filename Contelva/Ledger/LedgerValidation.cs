using System.ComponentModel.DataAnnotations;
using Contelva.Data;
using Contelva.Localization;
using Microsoft.Extensions.Localization;

namespace Contelva.Ledger;

/// <summary>The rules that incomes and expenses share.</summary>
public static class LedgerValidation
{
    public static IEnumerable<ValidationResult> PlainTexts(
        IStringLocalizer<ContelvaResource> localizer, params (string Name, string? Text)[] fields)
    {
        foreach (var (name, text) in fields)
        {
            if (!PlainText.IsValid(text))
            {
                yield return new(localizer["Ledger:ControlCharacters"], [name]);
            }
        }
    }

    /// <summary>Rejected rather than rounded: the saved base is the one of the document.</summary>
    public static IEnumerable<ValidationResult> Base(
        IStringLocalizer<ContelvaResource> localizer, string name, decimal? value)
    {
        if (value is { } amount && !Money.IsValid(amount, 0.01m, Money.Max))
        {
            yield return new(localizer["Ledger:BaseOutOfRange", Money.Max], [name]);
        }
    }
}
