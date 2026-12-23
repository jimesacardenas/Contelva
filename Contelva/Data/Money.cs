namespace Contelva.Data;

/// <summary>What an amount or a percentage sent by a client must fit in: numeric with two decimals.</summary>
public static class Money
{
    /// <summary>The largest amount that fits in numeric(12,2).</summary>
    public const decimal Max = 9_999_999_999.99m;

    /// <summary>Anything else is rejected, never rounded.</summary>
    public static bool IsValid(decimal value, decimal min, decimal max) =>
        value >= min && value <= max && value == decimal.Round(value, 2);
}
