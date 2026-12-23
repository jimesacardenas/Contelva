using Contelva.Taxes.Engine;

namespace Contelva.Tests.Taxes;

public class Model303Tests
{
    private static IncomeEntry Income(int quarter, decimal @base, int year = 2027) =>
        new(Guid.NewGuid(), new DateOnly(year, quarter * 3 - 1, 1), @base, Amounts.PercentageOf(@base, 21), 0m);

    private static ExpenseEntry Expense(int quarter, decimal vat, decimal vatPct = 100, int year = 2027) =>
        new(Guid.NewGuid(), new DateOnly(year, quarter * 3 - 1, 1), 100m, vat, vatPct, 100m);

    private static IReadOnlyList<Model303Quarter> Calculate(
        IncomeEntry[] incomes,
        ExpenseEntry[] expenses,
        Dictionary<int, Model303Filing>? declared = null,
        Model303Filing? previousLastQuarter = null,
        decimal? openingCredit = null) =>
        Model303.Calculate(2027, incomes, expenses, declared, previousLastQuarter, openingCredit);

    [Theory]
    [InlineData(2026)]
    [InlineData(2027)]
    public void The_result_is_the_vat_charged_less_the_deductible_vat(int year) // CP-01
    {
        var first = Model303.Calculate(year, [Income(1, 5_000, year)], [Expense(1, 210, year: year)])[0];

        Assert.Equal(1_050m, first.VatCharged);
        Assert.Equal(210m, first.VatDeductible);
        Assert.Equal(0m, first.CreditApplied);
        Assert.Equal(840m, first.Result);
        Assert.Equal(840m, first.ToSetAside);
    }

    [Fact] // CP-03
    public void A_declared_positive_quarter_leaves_nothing_to_the_next_one()
    {
        var quarters = Calculate(
            [Income(1, 5_000), Income(2, 4_000)],
            [Expense(1, 210), Expense(2, 105)],
            declared: new() { [1] = new(840m) });

        Assert.Equal(735m, quarters[1].Result);
    }

    [Fact] // CP-04
    public void Only_the_deductible_part_of_the_vat_is_taken_off() =>
        Assert.Equal(10.50m, Calculate([], [Expense(1, 21, vatPct: 50)])[0].VatDeductible);

    [Fact] // CP-05
    public void A_negative_result_is_taken_off_the_next_quarter()
    {
        var quarters = Calculate(
            [new IncomeEntry(Guid.NewGuid(), new DateOnly(2027, 2, 1), 0m, 100m, 0m),
             new IncomeEntry(Guid.NewGuid(), new DateOnly(2027, 5, 1), 0m, 500m, 0m)],
            [Expense(1, 300)]);

        Assert.Equal(-200m, quarters[0].Result);
        Assert.Equal(0m, quarters[0].ToSetAside);
        Assert.Equal(200m, quarters[1].CreditApplied);
        Assert.Equal(300m, quarters[1].ToSetAside);
    }

    [Fact]
    public void The_credit_lasts_until_it_is_used_up()
    {
        var quarters = Calculate([Income(2, 500), Income(3, 2_000)], [Expense(1, 300)]);

        Assert.Equal(-195m, quarters[1].Result);
        Assert.Equal(195m, quarters[2].CreditApplied);
        Assert.Equal(225m, quarters[2].Result);
        Assert.Equal(0m, quarters[3].CreditApplied);
    }

    [Theory] // CP-09
    [InlineData(false, 0)]
    [InlineData(true, 800)]
    public void The_last_quarter_of_the_year_before_is_carried_unless_refunded(bool refunded, int toSetAside)
    {
        var before = Model303.Calculate(
            2026,
            [new IncomeEntry(Guid.NewGuid(), new DateOnly(2026, 11, 1), 0m, 200m, 0m)],
            [Expense(4, 1_000, year: 2026)]);
        Assert.Equal(-800m, before[3].Result);

        var first = Calculate(
            [new IncomeEntry(Guid.NewGuid(), new DateOnly(2027, 2, 1), 0m, 1_000m, 0m)],
            [Expense(1, 200)],
            previousLastQuarter: new(before[3].Result, refunded))[0];

        Assert.Equal(toSetAside, first.ToSetAside);
    }

    [Theory] // the declared result counts for the balance; the quarter still shows the estimate
    [InlineData(-50, 50)]
    [InlineData(10, 0)]
    public void What_was_declared_replaces_the_estimate_in_later_quarters(int declared, int credit)
    {
        var quarters = Calculate([], [Expense(1, 300)], declared: new() { [1] = new(declared) });

        Assert.Equal(-300m, quarters[0].Result);
        Assert.Equal(credit, quarters[1].CreditApplied);
    }

    [Fact]
    public void Only_the_last_quarter_can_be_refunded()
    {
        var quarters = Calculate([], [Expense(1, 300)], declared: new() { [1] = new(-300m, Refunded: true) });

        Assert.Equal(300m, quarters[1].CreditApplied);
    }

    [Fact]
    public void Without_the_year_before_the_opening_credit_applies() =>
        Assert.Equal(550m, Calculate([Income(1, 5_000)], [], openingCredit: 500m)[0].Result);

    [Theory] // the last quarter of the year before decides, even when it leaves nothing
    [InlineData(-30, false, 30)]
    [InlineData(-30, true, 0)]
    [InlineData(0, false, 0)]
    public void The_year_before_wins_over_the_opening_credit(int result, bool refunded, int credit) =>
        Assert.Equal(
            credit,
            Calculate([], [], previousLastQuarter: new(result, refunded), openingCredit: 500m)[0].CreditApplied);

    [Fact] // CP-11
    public void Each_income_brings_its_own_rounded_vat() =>
        Assert.Equal(0.11m, Calculate([Income(1, 0.50m)], [])[0].Result);

    [Fact] // CP-12: the service leaves the voided income out
    public void A_record_that_is_not_passed_does_not_count() =>
        Assert.Equal(630m, Calculate([Income(1, 4_000)], [Expense(1, 210)])[0].Result);

    [Fact]
    public void Each_quarter_names_its_records_and_ignores_other_years()
    {
        var income = Income(2, 100);
        var expense = Expense(2, 21);

        var quarters = Calculate([income, Income(2, 100, year: 2026)], [expense, Expense(2, 21, year: 2028)]);

        Assert.Equal([1, 2, 3, 4], quarters.Select(q => q.Quarter));
        Assert.Empty(quarters[0].IncomeIds);
        Assert.Equal([income.Id], quarters[1].IncomeIds);
        Assert.Equal([expense.Id], quarters[1].ExpenseIds);
        Assert.Equal(0m, quarters[1].Result);
    }

    [Fact]
    public void A_year_without_rules_is_an_error() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Model303.Calculate(2025, [], []));
}
