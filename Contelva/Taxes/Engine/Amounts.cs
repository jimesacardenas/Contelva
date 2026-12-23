namespace Contelva.Taxes.Engine;

public static class Amounts
{
    /// <summary>A percentage of an amount, rounded to cents. Each record is rounded on its own.</summary>
    public static decimal PercentageOf(decimal amount, decimal rate) =>
        decimal.Round(amount * rate / 100, 2, MidpointRounding.AwayFromZero);
}
