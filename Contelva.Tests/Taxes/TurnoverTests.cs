using Contelva.Taxes.Engine;

namespace Contelva.Tests.Taxes;

public class TurnoverTests
{
    [Theory]
    [InlineData("2025-07-01", 2027, "79347.82608695652")] // 184 of 365 days
    [InlineData("2024-07-01", 2026, "79565.21739130435")] // 184 of 366 days
    [InlineData("2025-01-01", 2027, "40000")]
    [InlineData("2025-12-31", 2027, "14600000")]
    [InlineData("2024-07-01", 2027, "40000")]
    [InlineData("2026-07-01", 2027, "40000")]
    public void Turnover_is_raised_to_a_full_year_only_when_the_activity_started_in_it(
        string start, int taxYear, string expected) =>
        Assert.Equal(
            decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture),
            Turnover.OfReferenceYear(40_000m, DateOnly.Parse(start, System.Globalization.CultureInfo.InvariantCulture), taxYear),
            precision: 2);

    [Theory]
    [InlineData(2026, 2024)]
    [InlineData(2027, 2025)]
    public void The_reference_year_is_two_years_back(int taxYear, int expected) =>
        Assert.Equal(expected, Turnover.ReferenceYear(taxYear));
}
