using Contelva.Data;
using Contelva.Taxes.Engine;
using Volo.Abp.Domain.Entities;

namespace Contelva.Ledger;

/// <summary>An invoice issued by the user (RF-03). It is never edited, only voided.</summary>
public class Income : AggregateRoot<Guid>, IUserOwned, IVoidable
{
    public const int MaxNumberLength = 50;

    public const int MaxCustomerLength = 200;

    public Guid UserId { get; private set; }

    public string Number { get; private set; } = null!;

    public string Customer { get; private set; } = null!;

    public DateOnly IssueDate { get; private set; }

    public DateOnly? OperationDate { get; private set; }

    /// <summary>The date that decides the quarter.</summary>
    public DateOnly AccrualDate { get; private set; }

    /// <summary>The number is unique within this year.</summary>
    public int IssueYear { get; private set; }

    public decimal Base { get; private set; }

    public decimal VatRate { get; private set; }

    public decimal VatAmount { get; private set; }

    public decimal WithholdingRate { get; private set; }

    public decimal WithholdingAmount { get; private set; }

    public RecordSource Source { get; private set; }

    public DateTime? VoidedAt { get; private set; }

    protected Income()
    {
    }

    public Income(
        Guid id,
        Guid userId,
        string number,
        string customer,
        DateOnly issueDate,
        DateOnly? operationDate,
        decimal @base,
        decimal vatRate,
        decimal withholdingRate) : base(id)
    {
        UserId = userId;
        Number = number;
        Customer = customer;
        IssueDate = issueDate;
        OperationDate = operationDate;
        AccrualDate = operationDate ?? issueDate;
        IssueYear = issueDate.Year;
        Base = @base;
        VatRate = vatRate;
        VatAmount = Amounts.PercentageOf(@base, vatRate);
        WithholdingRate = withholdingRate;
        WithholdingAmount = Amounts.PercentageOf(@base, withholdingRate);
        Source = RecordSource.Manual;
    }
}
