namespace Contelva.Taxes.Engine;

/// <summary>Whether the model 130 has to be filed and, if not, why.</summary>
public enum Model130Status
{
    Required = 0,
    ExemptByWithholdings = 1,
    ExemptByRefund = 2,
    /// <summary>A professional in the first year of activity: the income of each quarter decides.</summary>
    DependsOnEachQuarter = 3,
}

/// <summary>What the obligation to file the model 130 of a year depends on.</summary>
public record Model130Facts(
    int Year,
    bool IsProfessional,
    DateOnly ActivityStartDate,
    decimal? PreviousYearWithheldPct,
    decimal ReferenceTurnover,
    decimal ReferenceTaxBalance,
    decimal ReferenceInstalments);

/// <summary>The income from 1 January to the end of a quarter, and the part of it that had withholding.</summary>
public record IncomeSinceJanuary(decimal Total, decimal Withheld);

public static class Model130Obligation
{
    private const decimal WithheldShare = 0.70m;
    private const decimal RefundTurnoverLimit = 85_000m;
    private const int FirstYearOfRefundExemption = 2027;

    /// <summary>The income of a quarter only counts in the year the activity starts.</summary>
    public static Model130Status StatusOf(Model130Facts facts, IncomeSinceJanuary? income = null)
    {
        var isFirstYear = facts.ActivityStartDate.Year >= facts.Year;

        if (facts.IsProfessional && !isFirstYear && facts.PreviousYearWithheldPct >= WithheldShare * 100)
        {
            return Model130Status.ExemptByWithholdings;
        }

        // Without income yet there is nothing to measure the share on.
        if (facts.IsProfessional && isFirstYear && income is { Total: > 0 }
            && income.Withheld >= WithheldShare * income.Total)
        {
            return Model130Status.ExemptByWithholdings;
        }

        if (HasRefundExemption(facts))
        {
            return Model130Status.ExemptByRefund;
        }

        return facts.IsProfessional && isFirstYear && income is null
            ? Model130Status.DependsOnEachQuarter
            : Model130Status.Required;
    }

    private static bool HasRefundExemption(Model130Facts facts) =>
        facts.Year >= FirstYearOfRefundExemption
        && Turnover.OfReferenceYear(facts.ReferenceTurnover, facts.ActivityStartDate, facts.Year) < RefundTurnoverLimit
        && facts.ReferenceTaxBalance < 0
        && -facts.ReferenceTaxBalance >= facts.ReferenceInstalments;
}
