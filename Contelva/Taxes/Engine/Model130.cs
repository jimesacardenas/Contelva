namespace Contelva.Taxes.Engine;

/// <summary>
/// The boxes of the model 130, cumulative from 1 January, and the records they are made of. They are the estimate:
/// when the quarter was declared, boxes 14 to 19 follow the declared box 07.
/// </summary>
public record Model130Boxes(
    decimal Box03,
    decimal Box04,
    decimal Box05,
    decimal Box06,
    decimal Box07,
    decimal Box13,
    decimal Box14,
    decimal Box15,
    decimal Box19,
    IReadOnlyList<Guid> IncomeIds,
    IReadOnlyList<Guid> ExpenseIds);

/// <summary>
/// The model 130 of one quarter. There is no status before the activity starts, and no boxes when there is nothing
/// to file.
/// </summary>
public record Model130Quarter(int Quarter, Model130Status? Status, Model130Boxes? Boxes)
{
    public decimal Payment => Math.Max(0, Boxes?.Box19 ?? 0);
}

public static class Model130
{
    /// <summary>The four quarters of a year, in order, because each one depends on the ones before.</summary>
    /// <param name="incomes">The records that are not voided. Those of other years are ignored.</param>
    /// <param name="expenses">The records that are not voided. Those of other years are ignored.</param>
    /// <param name="declaredBox07">The box 07 of the quarters already declared, by quarter.</param>
    public static IReadOnlyList<Model130Quarter> Calculate(
        Model130Facts facts,
        decimal previousYearNetIncome,
        IReadOnlyCollection<IncomeEntry> incomes,
        IReadOnlyCollection<ExpenseEntry> expenses,
        IReadOnlyDictionary<int, decimal>? declaredBox07 = null)
    {
        var rate = TaxRules.Of(facts.Year).Model130Rate;
        var reduction = ReductionFor(previousYearNetIncome);
        var quarters = new List<Model130Quarter>();
        var paidBefore = 0m;
        var negativeBalance = 0m;

        for (var quarter = 1; quarter <= 4; quarter++)
        {
            if (new DateOnly(facts.Year, quarter * 3, 1).AddMonths(1) <= facts.ActivityStartDate)
            {
                quarters.Add(new Model130Quarter(quarter, null, null));
                continue;
            }

            var incomesSoFar = incomes
                .Where(i => i.AccrualDate.Year == facts.Year && Quarters.Of(i.AccrualDate) <= quarter)
                .ToList();
            var expensesSoFar = expenses
                .Where(e => e.Date.Year == facts.Year && Quarters.Of(e.Date) <= quarter)
                .ToList();

            var income = incomesSoFar.Sum(i => i.Base);
            var status = Model130Obligation.StatusOf(
                facts,
                new IncomeSinceJanuary(income, incomesSoFar.Where(i => i.WithholdingAmount > 0).Sum(i => i.Base)));
            var isRequired = status == Model130Status.Required;
            decimal? declared = declaredBox07 is not null && declaredBox07.TryGetValue(quarter, out var amount)
                ? amount
                : null;

            // Without obligation and without declaration, the quarter adds nothing and keeps the balance.
            if (!isRequired && declared is null)
            {
                quarters.Add(new Model130Quarter(quarter, status, null));
                continue;
            }

            var box03 = income - expensesSoFar.Sum(IncomeTaxExpense);
            var box04 = Amounts.PercentageOf(Math.Max(0, box03), rate);
            var box06 = incomesSoFar.Sum(i => i.WithholdingAmount);
            var box07 = box04 - paidBefore - box06;
            var effectiveBox07 = declared ?? box07;
            var box14 = Math.Max(0, effectiveBox07) - reduction;
            var box15 = Math.Min(negativeBalance, Math.Max(0, box14));
            var box19 = box14 - box15;

            var boxes = new Model130Boxes(
                box03, box04, paidBefore, box06, box07, reduction, box14, box15, box19,
                incomesSoFar.Select(i => i.Id).ToList(),
                expensesSoFar.Select(e => e.Id).ToList());
            quarters.Add(new Model130Quarter(quarter, status, isRequired ? boxes : null));

            paidBefore += Math.Max(0, effectiveBox07);
            negativeBalance += Math.Max(0, -box19) - box15;
        }

        return quarters;
    }

    private static decimal IncomeTaxExpense(ExpenseEntry expense) =>
        Amounts.PercentageOf(
            expense.Base + expense.VatAmount - expense.DeductibleVat, expense.IncomeTaxDeductiblePct);

    private static decimal ReductionFor(decimal previousYearNetIncome) => previousYearNetIncome switch
    {
        <= 9_000m => 100m,
        <= 10_000m => 75m,
        <= 11_000m => 50m,
        <= 12_000m => 25m,
        _ => 0m,
    };
}
