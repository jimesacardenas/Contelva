namespace Contelva.Taxes.Engine;

public static class TaxYears
{
    /// <summary>The years with tax rules. A year without rules never borrows those of another one.</summary>
    public static bool HasRules(int year) => year is 2026 or 2027;
}
