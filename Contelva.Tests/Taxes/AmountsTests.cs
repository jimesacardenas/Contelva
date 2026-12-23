using System.Globalization;
using Contelva.Taxes.Engine;

namespace Contelva.Tests.Taxes;

public class AmountsTests
{
    [Theory]
    [InlineData("0.50", 21, "0.11")] // CP-11
    [InlineData("0.50", 19, "0.10")]
    [InlineData("1000", 15, "150")]
    [InlineData("1000", 0, "0")]
    public void A_percentage_of_an_amount_is_rounded_away_from_zero(string amount, int rate, string expected) =>
        Assert.Equal(
            decimal.Parse(expected, CultureInfo.InvariantCulture),
            Amounts.PercentageOf(decimal.Parse(amount, CultureInfo.InvariantCulture), rate));
}
