using Volo.Abp.Application.Dtos;

namespace Contelva.Ledger;

public class IncomeDto : EntityDto<Guid>
{
    public string Number { get; set; } = null!;

    public string Customer { get; set; } = null!;

    public DateOnly IssueDate { get; set; }

    public DateOnly? OperationDate { get; set; }

    public DateOnly AccrualDate { get; set; }

    public decimal Base { get; set; }

    public decimal VatRate { get; set; }

    public decimal VatAmount { get; set; }

    public decimal WithholdingRate { get; set; }

    public decimal WithholdingAmount { get; set; }

    public RecordSource Source { get; set; }

    public DateTime? VoidedAt { get; set; }
}
