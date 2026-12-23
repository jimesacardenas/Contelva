namespace Contelva.Taxes.Engine;

public static class TaxYears
{
    /// <summary>The years with tax rules. A year without rules never borrows those of another one.</summary>
    public static IReadOnlyList<int> WithRules { get; } = [2026, 2027];

    public static bool HasRules(int year) => WithRules.Contains(year);
}
