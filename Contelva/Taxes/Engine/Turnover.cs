namespace Contelva.Taxes.Engine;

/// <summary>The "cifra de negocios" of the reference year and the limit of the supported profile.</summary>
public static class Turnover
{
    /// <summary>This amount or more is not supported.</summary>
    private const decimal Limit = 250_000m;

    /// <summary>The last year whose income tax return was due before the first instalment of the tax year.</summary>
    public static int ReferenceYear(int taxYear) => taxYear - 2;

    /// <summary>
    /// The turnover of the reference year, raised to a full year, by days, when the activity started during it.
    /// It is not rounded, so that rounding never moves it across a limit.
    /// </summary>
    public static decimal OfReferenceYear(decimal turnover, DateOnly activityStart, int taxYear)
    {
        var referenceYear = ReferenceYear(taxYear);
        if (activityStart.Year != referenceYear)
        {
            return turnover;
        }

        var daysInYear = DateTime.IsLeapYear(referenceYear) ? 366 : 365;

        return turnover * daysInYear / (daysInYear - activityStart.DayOfYear + 1);
    }

    public static bool IsSupported(decimal turnover, DateOnly activityStart, int taxYear) =>
        OfReferenceYear(turnover, activityStart, taxYear) < Limit;
}
