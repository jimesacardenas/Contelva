using Volo.Abp.Application.Dtos;

namespace Contelva.Ledger;

public class ExpenseDto : EntityDto<Guid>
{
    public string Supplier { get; set; } = null!;

    public DateOnly Date { get; set; }

    public string Concept { get; set; } = null!;

    public decimal Base { get; set; }

    public decimal VatAmount { get; set; }

    public decimal VatDeductiblePct { get; set; }

    public decimal IncomeTaxDeductiblePct { get; set; }

    public RecordSource Source { get; set; }

    public DateTime? VoidedAt { get; set; }
}
