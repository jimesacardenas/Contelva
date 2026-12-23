namespace Contelva.Taxes.Engine;

/// <summary>The rules that change from one tax year to another.</summary>
public record TaxRules(decimal Model130Rate)
{
    /// <summary>A year without rules is an error: it never borrows those of another one.</summary>
    public static TaxRules Of(int year) => year switch
    {
        2026 => TaxRules2026.Rules,
        2027 => TaxRules2027.Rules,
        _ => throw new ArgumentOutOfRangeException(nameof(year), year, "There are no tax rules for this year."),
    };
}

public static class TaxRules2026
{
    public static readonly TaxRules Rules = new(Model130Rate: 20m);
}

public static class TaxRules2027
{
    public static readonly TaxRules Rules = new(Model130Rate: 19m);
}
