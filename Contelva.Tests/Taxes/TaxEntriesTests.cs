using System.Globalization;
using Contelva.Taxes.Engine;

namespace Contelva.Tests.Taxes;

public class TaxEntriesTests
{
    [Theory]
    [InlineData("21", 50, "10.50")] // CP-04
    [InlineData("21", 100, "21.00")]
    [InlineData("21", 0, "0.00")]
    [InlineData("0.25", 50, "0.13")] // 0.125: the middle goes away from zero
    public void Deductible_vat_is_rounded_on_each_expense(string vat, int pct, string expected)
    {
        var expense = new ExpenseEntry(Guid.NewGuid(), new DateOnly(2027, 1, 1), 100m, Amount(vat), pct, 100m);

        Assert.Equal(Amount(expected), expense.DeductibleVat);
    }

    [Theory]
    [InlineData(1, 1, 1)]
    [InlineData(3, 31, 1)]
    [InlineData(4, 1, 2)]
    [InlineData(6, 30, 2)]
    [InlineData(7, 1, 3)]
    [InlineData(9, 30, 3)]
    [InlineData(10, 1, 4)]
    [InlineData(12, 31, 4)]
    public void Quarter_of_a_date(int month, int day, int quarter) =>
        Assert.Equal(quarter, Quarters.Of(new DateOnly(2027, month, day)));

    private static decimal Amount(string value) => decimal.Parse(value, CultureInfo.InvariantCulture);
}
