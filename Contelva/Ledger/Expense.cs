using Contelva.Data;
using Volo.Abp.Domain.Entities;

namespace Contelva.Ledger;

/// <summary>A purchase of the user (RF-04). It is never edited, only voided.</summary>
public class Expense : AggregateRoot<Guid>, IUserOwned, IVoidable
{
    public const int MaxSupplierLength = 200;

    public const int MaxConceptLength = 200;

    public Guid UserId { get; private set; }

    public string Supplier { get; private set; } = null!;

    /// <summary>The date that decides the quarter.</summary>
    public DateOnly Date { get; private set; }

    public string Concept { get; private set; } = null!;

    public decimal Base { get; private set; }

    public decimal VatAmount { get; private set; }

    public decimal VatDeductiblePct { get; private set; }

    public decimal IncomeTaxDeductiblePct { get; private set; }

    public RecordSource Source { get; private set; }

    public DateTime? VoidedAt { get; private set; }

    protected Expense()
    {
    }

    public Expense(
        Guid id,
        Guid userId,
        string supplier,
        DateOnly date,
        string concept,
        decimal @base,
        decimal vatAmount,
        decimal vatDeductiblePct,
        decimal incomeTaxDeductiblePct) : base(id)
    {
        UserId = userId;
        Supplier = supplier;
        Date = date;
        Concept = concept;
        Base = @base;
        VatAmount = vatAmount;
        VatDeductiblePct = vatDeductiblePct;
        IncomeTaxDeductiblePct = incomeTaxDeductiblePct;
        Source = RecordSource.Manual;
    }
}
