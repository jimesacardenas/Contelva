using Contelva.Data;
using Contelva.Taxes.Engine;
using Volo.Abp.Domain.Entities;

namespace Contelva.Profiles;

/// <summary>What a user declares about one tax year (RF-02). There is one per user and year.</summary>
public class TaxProfile : AggregateRoot<Guid>, IUserOwned
{
    public Guid UserId { get; private set; }

    public int Year { get; private set; }

    public ActivityType ActivityType { get; set; }

    public DateOnly ActivityStartDate { get; set; }

    public decimal PreviousYearNetIncome { get; set; }

    /// <summary>Only for professionals.</summary>
    public decimal? PreviousYearWithheldPct { get; set; }

    /// <summary>Only when the previous year is not in Contelva.</summary>
    public decimal? OpeningVatCredit { get; set; }

    public decimal ReferenceTurnover { get; set; }

    /// <summary>The "cuota diferencial" of the reference year. It can be negative.</summary>
    public decimal ReferenceTaxBalance { get; set; }

    public decimal ReferenceInstalments { get; set; }

    protected TaxProfile()
    {
    }

    public TaxProfile(Guid id, Guid userId, int year) : base(id)
    {
        UserId = userId;
        Year = year;
    }

    /// <summary>What decides whether the model 130 of this year has to be filed.</summary>
    public Model130Facts ToModel130Facts() => new(
        Year,
        ActivityType == ActivityType.Professional,
        ActivityStartDate,
        PreviousYearWithheldPct,
        ReferenceTurnover,
        ReferenceTaxBalance,
        ReferenceInstalments);
}
