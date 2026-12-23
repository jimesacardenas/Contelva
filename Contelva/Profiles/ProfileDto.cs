namespace Contelva.Profiles;

public class ProfileDto
{
    public int Year { get; set; }

    public ActivityType ActivityType { get; set; }

    public DateOnly ActivityStartDate { get; set; }

    public decimal PreviousYearNetIncome { get; set; }

    public decimal? PreviousYearWithheldPct { get; set; }

    public decimal? OpeningVatCredit { get; set; }

    public decimal ReferenceTurnover { get; set; }

    public decimal ReferenceTaxBalance { get; set; }

    public decimal ReferenceInstalments { get; set; }
}
