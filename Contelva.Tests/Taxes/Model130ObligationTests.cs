using Contelva.Taxes.Engine;

namespace Contelva.Tests.Taxes;

public class Model130ObligationTests
{
    private static Model130Facts Facts(int year = 2027) => new(
        Year: year,
        IsProfessional: true,
        ActivityStartDate: new DateOnly(2020, 3, 15),
        PreviousYearWithheldPct: 0m,
        ReferenceTurnover: 100_000m,
        ReferenceTaxBalance: 0m,
        ReferenceInstalments: 0m);

    private static Model130Facts FirstYear() =>
        Facts() with { ActivityStartDate = new DateOnly(2027, 1, 10), PreviousYearWithheldPct = 100m };

    [Theory] // CP-13a
    [InlineData(2026, 70.00, Model130Status.ExemptByWithholdings)]
    [InlineData(2027, 70.00, Model130Status.ExemptByWithholdings)]
    [InlineData(2027, 69.99, Model130Status.Required)]
    public void Professional_with_70_percent_withheld_last_year_does_not_file(
        int year, double pct, Model130Status expected) =>
        Assert.Equal(expected, Model130Obligation.StatusOf(Facts(year) with { PreviousYearWithheldPct = (decimal)pct }));

    [Fact]
    public void Withholdings_do_not_exempt_a_business() =>
        Assert.Equal(Model130Status.Required, Model130Obligation.StatusOf(
            Facts() with { IsProfessional = false, PreviousYearWithheldPct = 100m }));

    [Theory] // CP-13b
    [InlineData(2027, 84_999.99, -1500, 1500, Model130Status.ExemptByRefund)]
    [InlineData(2027, 84_999.99, -1500, 1600, Model130Status.Required)]
    [InlineData(2027, 85_000.00, -1500, 1500, Model130Status.Required)]
    [InlineData(2027, 84_999.99, 0, 0, Model130Status.Required)]
    [InlineData(2027, 84_999.99, 1500, 0, Model130Status.Required)]
    [InlineData(2026, 84_999.99, -1500, 1500, Model130Status.Required)]
    public void From_2027_a_refund_in_the_reference_year_exempts(
        int year, double turnover, double balance, double instalments, Model130Status expected) =>
        Assert.Equal(expected, Model130Obligation.StatusOf(Facts(year) with
        {
            ReferenceTurnover = (decimal)turnover,
            ReferenceTaxBalance = (decimal)balance,
            ReferenceInstalments = (decimal)instalments,
        }));

    [Fact] // Pending an adviser: no activity in the reference year is a turnover of 0.
    public void A_refund_also_exempts_an_activity_started_after_the_reference_year() =>
        Assert.Equal(Model130Status.ExemptByRefund, Model130Obligation.StatusOf(FirstYear() with
        {
            ReferenceTurnover = 0m,
            ReferenceTaxBalance = -300m,
        }));

    [Fact]
    public void The_refund_limit_uses_the_turnover_of_a_full_year() =>
        // 42,850 in the second half of 2025 are 85,001.90 in a full year.
        Assert.Equal(Model130Status.Required, Model130Obligation.StatusOf(Facts() with
        {
            ActivityStartDate = new DateOnly(2025, 7, 1),
            ReferenceTurnover = 42_850m,
            ReferenceTaxBalance = -1500m,
        }));

    [Theory] // CP-13c
    [InlineData(1000, 700, Model130Status.ExemptByWithholdings)]
    [InlineData(1000, 699.99, Model130Status.Required)]
    [InlineData(0, 0, Model130Status.Required)]
    public void In_the_first_year_the_70_percent_is_measured_since_January(
        double income, double withheld, Model130Status expected) =>
        Assert.Equal(expected, Model130Obligation.StatusOf(
            FirstYear(), new IncomeSinceJanuary((decimal)income, (decimal)withheld)));

    [Fact]
    public void In_the_first_year_the_quarters_decide_until_their_income_is_known() =>
        Assert.Equal(Model130Status.DependsOnEachQuarter, Model130Obligation.StatusOf(FirstYear()));

    [Fact]
    public void The_income_of_the_quarter_does_not_count_after_the_first_year() =>
        Assert.Equal(Model130Status.Required, Model130Obligation.StatusOf(Facts(), new IncomeSinceJanuary(1000m, 1000m)));
}
