using System.Globalization;
using Contelva.Taxes.Engine;

namespace Contelva.Tests.Taxes;

public class Model130Tests
{
    private static Model130Facts Facts(int year = 2027) => new(
        Year: year,
        IsProfessional: true,
        ActivityStartDate: new DateOnly(2020, 3, 15),
        PreviousYearWithheldPct: 0m,
        ReferenceTurnover: 100_000m,
        ReferenceTaxBalance: 0m,
        ReferenceInstalments: 0m);

    private static IncomeEntry Income(int quarter, decimal @base, decimal withholding = 0m, int year = 2027) =>
        new(Guid.NewGuid(), new DateOnly(year, quarter * 3 - 1, 1), @base, Amounts.PercentageOf(@base, 21), withholding);

    private static ExpenseEntry Expense(
        int quarter, decimal @base, decimal? vat = null, decimal vatPct = 100, decimal irpfPct = 100, int year = 2027) =>
        new(Guid.NewGuid(), new DateOnly(year, quarter * 3 - 1, 1), @base,
            vat ?? Amounts.PercentageOf(@base, 21), vatPct, irpfPct);

    private static IReadOnlyList<Model130Quarter> Calculate(
        IncomeEntry[] incomes,
        ExpenseEntry[] expenses,
        Model130Facts? facts = null,
        decimal previousNet = 20_000m,
        Dictionary<int, decimal>? declared = null) =>
        Model130.Calculate(facts ?? Facts(), previousNet, incomes, expenses, declared);

    private static IncomeEntry[] Cp03Incomes() => [Income(1, 5_000, 300), Income(2, 4_000, 300)];

    private static ExpenseEntry[] Cp03Expenses() => [Expense(1, 1_000), Expense(2, 500)];

    [Theory]
    [InlineData(2027, 760, 460)] // CP-01
    [InlineData(2026, 800, 500)] // CP-02
    public void The_rate_of_the_year_applies_to_the_net_income(int year, int box04, int payment)
    {
        var first = Calculate([Income(1, 5_000, 300, year)], [Expense(1, 1_000, year: year)], Facts(year))[0];

        Assert.Equal(Model130Status.Required, first.Status);
        Assert.Equal(4_000m, first.Boxes!.Box03);
        Assert.Equal(box04, first.Boxes.Box04);
        Assert.Equal(300m, first.Boxes.Box06);
        Assert.Equal(payment, first.Payment);
    }

    [Theory]
    [InlineData(true)] // CP-03, the first quarter declared
    [InlineData(false)] // CP-06, not declared
    public void The_second_quarter_is_cumulative_and_takes_off_the_first(bool isDeclared)
    {
        var quarters = Calculate(
            Cp03Incomes(), Cp03Expenses(), declared: isDeclared ? new() { [1] = 460m } : null);

        var second = quarters[1].Boxes!;
        Assert.Equal(460m, quarters[0].Payment);
        Assert.Equal(1_425m, second.Box04);
        Assert.Equal(460m, second.Box05);
        Assert.Equal(600m, second.Box06);
        Assert.Equal(365m, quarters[1].Payment);
    }

    [Fact] // CP-08
    public void What_was_declared_replaces_the_estimate_in_later_quarters()
    {
        var quarters = Calculate(Cp03Incomes(), Cp03Expenses(), declared: new() { [1] = 400m });

        Assert.Equal(460m, quarters[0].Boxes!.Box07);
        Assert.Equal(400m, quarters[0].Boxes!.Box19);
        Assert.Equal(400m, quarters[1].Boxes!.Box05);
        Assert.Equal(425m, quarters[1].Payment);
    }

    [Fact] // CP-07
    public void A_negative_result_is_taken_off_a_later_quarter()
    {
        var quarters = Calculate(
            [Income(1, 1_000), Income(2, 2_000)], [Expense(1, 600), Expense(2, 600)], previousNet: 8_000m);

        Assert.Equal(-24m, quarters[0].Boxes!.Box19);
        Assert.Equal(0m, quarters[0].Payment);
        Assert.Equal(76m, quarters[1].Boxes!.Box05);
        Assert.Equal(24m, quarters[1].Boxes!.Box15);
        Assert.Equal(142m, quarters[1].Payment);
    }

    [Theory]
    [InlineData("9000", 100)]
    [InlineData("9000.01", 75)]
    [InlineData("10000", 75)]
    [InlineData("10000.01", 50)]
    [InlineData("11000", 50)]
    [InlineData("11000.01", 25)]
    [InlineData("12000", 25)]
    [InlineData("12000.01", 0)]
    [InlineData("0", 100)]
    public void The_net_income_of_last_year_sets_the_reduction(string previousNet, int box13) =>
        Assert.Equal(box13, Calculate([], [], previousNet: decimal.Parse(previousNet, CultureInfo.InvariantCulture))[0]
            .Boxes!.Box13);

    [Fact] // CP-10
    public void A_new_year_starts_from_zero()
    {
        var last = Calculate(
            [Income(1, 10_000, year: 2026)], [Expense(1, 2_000, year: 2026)], Facts(2026),
            declared: new() { [1] = 400m, [2] = 400m, [3] = 400m })[3];
        var next = Calculate(
            [Income(1, 10_000, year: 2026), Income(1, 2_000)],
            [Expense(1, 2_000, year: 2026), Expense(1, 500)])[0];

        Assert.Equal(1_600m, last.Boxes!.Box04);
        Assert.Equal(400m, last.Payment);
        Assert.Equal(285m, next.Boxes!.Box04);
        Assert.Equal(0m, next.Boxes.Box05);
        Assert.Equal(285m, next.Payment);
    }

    [Fact] // CP-12: a voided record never reaches the engine
    public void Only_the_records_given_count()
    {
        var first = Calculate([Income(1, 4_000, 300)], [Expense(1, 1_000)])[0];

        Assert.Equal(570m, first.Boxes!.Box04);
        Assert.Equal(270m, first.Payment);
    }

    [Theory]
    [InlineData("100", "21", 50, 0, "0")] // CP-04
    [InlineData("100", "21", 50, 100, "110.50")]
    [InlineData("0", "0.03", 50, 50, "0.01")] // the VAT is rounded first, then the expense
    public void An_expense_counts_its_base_and_the_vat_that_is_not_deducted(
        string @base, string vat, int vatPct, int irpfPct, string expected)
    {
        var expense = Expense(1, Money(@base), Money(vat), vatPct, irpfPct);

        var first = Calculate([Income(1, 1_000)], [expense])[0];

        Assert.Equal(1_000m - Money(expected), first.Boxes!.Box03);
    }

    [Fact]
    public void A_loss_pays_nothing()
    {
        var first = Calculate([Income(1, 100)], [Expense(1, 500)])[0];

        Assert.Equal(-400m, first.Boxes!.Box03);
        Assert.Equal(0m, first.Boxes.Box04);
        Assert.Equal(0m, first.Payment);
    }

    [Fact] // CP-13c
    public void A_new_professional_with_70_percent_withheld_does_not_file_that_quarter()
    {
        var facts = Facts() with { ActivityStartDate = new DateOnly(2027, 1, 10), PreviousYearWithheldPct = null };

        var quarters = Calculate([Income(1, 700, 105), Income(1, 300), Income(2, 5_000)], [], facts);

        Assert.Equal(Model130Status.ExemptByWithholdings, quarters[0].Status);
        Assert.Null(quarters[0].Boxes);
        Assert.Equal(0m, quarters[0].Payment);
        Assert.Equal(Model130Status.Required, quarters[1].Status);
        Assert.Equal(0m, quarters[1].Boxes!.Box05);
    }

    [Fact]
    public void A_quarter_without_obligation_keeps_the_negative_balance()
    {
        var facts = Facts() with { ActivityStartDate = new DateOnly(2027, 1, 10), PreviousYearWithheldPct = null };
        // The second quarter has 70 % of the income since January withheld; the third one does not.
        var incomes = new[] { Income(1, 100), Income(2, 900, 135), Income(3, 2_000) };

        var quarters = Calculate(incomes, [], facts, previousNet: 0m);

        Assert.Equal(-81m, quarters[0].Boxes!.Box19);
        Assert.Null(quarters[1].Boxes);
        Assert.Equal(81m, quarters[2].Boxes!.Box15);
    }

    [Fact]
    public void A_quarter_without_obligation_counts_when_it_was_declared()
    {
        var facts = Facts() with { ActivityStartDate = new DateOnly(2027, 1, 10), PreviousYearWithheldPct = null };

        var quarters = Calculate(
            [Income(1, 1_000, 105), Income(2, 5_000)], [], facts, declared: new() { [1] = 50m });

        Assert.Equal(Model130Status.ExemptByWithholdings, quarters[0].Status);
        Assert.Null(quarters[0].Boxes);
        Assert.Equal(0m, quarters[0].Payment);
        Assert.Equal(50m, quarters[1].Boxes!.Box05);
    }

    [Fact]
    public void Quarters_that_end_before_the_activity_starts_do_not_count()
    {
        var facts = Facts() with { ActivityStartDate = new DateOnly(2027, 7, 1) };

        var quarters = Calculate(
            [Income(3, 2_000)], [], facts, previousNet: 0m, declared: new() { [1] = 500m });

        Assert.All(quarters.Take(2), q =>
        {
            Assert.Null(q.Status);
            Assert.Null(q.Boxes);
            Assert.Equal(0m, q.Payment);
        });
        Assert.Equal(0m, quarters[2].Boxes!.Box05);
        Assert.Equal(0m, quarters[2].Boxes!.Box15);
        Assert.Equal(280m, quarters[2].Payment);
    }

    [Fact]
    public void The_quarter_in_which_the_activity_starts_counts()
    {
        var facts = Facts() with { IsProfessional = false, ActivityStartDate = new DateOnly(2027, 3, 31) };

        Assert.Equal(Model130Status.Required, Calculate([], [], facts)[0].Status);
    }

    [Fact]
    public void Each_quarter_says_which_records_it_is_made_of()
    {
        var first = Income(1, 100);
        var second = Income(2, 100);
        var expense = Expense(2, 10);

        var quarters = Calculate([first, second], [expense]);

        Assert.Equal([first.Id], quarters[0].Boxes!.IncomeIds);
        Assert.Empty(quarters[0].Boxes!.ExpenseIds);
        Assert.Equal([first.Id, second.Id], quarters[1].Boxes!.IncomeIds);
        Assert.Equal([expense.Id], quarters[1].Boxes!.ExpenseIds);
    }

    [Fact]
    public void A_year_without_rules_is_an_error() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Calculate([], [], Facts(2028)));

    private static decimal Money(string amount) => decimal.Parse(amount, CultureInfo.InvariantCulture);
}
