namespace Contelva.Taxes.Engine;

/// <summary>
/// The result of a model 303 that later quarters start from: the declared one or, without it, the estimate.
/// Only the last quarter of a year can be refunded instead of carried.
/// </summary>
public record Model303Filing(decimal Result, bool Refunded = false);

/// <summary>
/// The estimate of the model 303 of one quarter and the records it is made of. A negative result keeps its sign.
/// </summary>
public record Model303Quarter(
    int Quarter,
    decimal VatCharged,
    decimal VatDeductible,
    decimal CreditApplied,
    decimal Result,
    IReadOnlyList<Guid> IncomeIds,
    IReadOnlyList<Guid> ExpenseIds)
{
    public decimal ToSetAside => Math.Max(0, Result);
}

public static class Model303
{
    /// <summary>The four quarters of a year, in order, because each one depends on the ones before.</summary>
    /// <param name="incomes">The records that are not voided. Those of other years are ignored.</param>
    /// <param name="expenses">The records that are not voided. Those of other years are ignored.</param>
    /// <param name="declared">The quarters already declared, by quarter.</param>
    /// <param name="previousLastQuarter">The last quarter of the year before, when the user has that year recorded.</param>
    /// <param name="openingCredit">The VAT credit to start with, used only without the year before.</param>
    public static IReadOnlyList<Model303Quarter> Calculate(
        int year,
        IReadOnlyCollection<IncomeEntry> incomes,
        IReadOnlyCollection<ExpenseEntry> expenses,
        IReadOnlyDictionary<int, Model303Filing>? declared = null,
        Model303Filing? previousLastQuarter = null,
        decimal? openingCredit = null)
    {
        // The formula is the same every year, but a year without rules is still an error.
        TaxRules.Of(year);

        var credit = previousLastQuarter is null ? openingCredit ?? 0 : CreditLeftBy(previousLastQuarter, 4);
        var quarters = new List<Model303Quarter>();

        for (var quarter = 1; quarter <= 4; quarter++)
        {
            var quarterIncomes = incomes
                .Where(i => i.AccrualDate.Year == year && Quarters.Of(i.AccrualDate) == quarter)
                .ToList();
            var quarterExpenses = expenses
                .Where(e => e.Date.Year == year && Quarters.Of(e.Date) == quarter)
                .ToList();

            var charged = quarterIncomes.Sum(i => i.VatAmount);
            var deductible = quarterExpenses.Sum(e => e.DeductibleVat);
            var result = charged - deductible - credit;

            quarters.Add(new Model303Quarter(
                quarter, charged, deductible, credit, result,
                quarterIncomes.Select(i => i.Id).ToList(),
                quarterExpenses.Select(e => e.Id).ToList()));

            var filing = declared is not null && declared.TryGetValue(quarter, out var filed)
                ? filed
                : new Model303Filing(result);
            credit = CreditLeftBy(filing, quarter);
        }

        return quarters;
    }

    private static decimal CreditLeftBy(Model303Filing filing, int quarter) =>
        quarter == 4 && filing.Refunded ? 0 : Math.Max(0, -filing.Result);
}
