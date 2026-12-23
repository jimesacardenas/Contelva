namespace Contelva.Taxes;

/// <summary>
/// The estimate of one model in one quarter and the records it is made of: those of the quarter in the model 303,
/// and those since 1 January in the model 130.
/// </summary>
public class EstimateDto
{
    public int Year { get; set; }

    public int Quarter { get; set; }

    public int Model { get; set; }

    /// <summary>Only when the model asked for is the 303.</summary>
    public Model303EstimateDto? Model303 { get; set; }

    /// <summary>Only when the model asked for is the 130.</summary>
    public Model130EstimateDto? Model130 { get; set; }

    public List<EstimateIncomeDto> Incomes { get; set; } = [];

    public List<EstimateExpenseDto> Expenses { get; set; } = [];
}

public class Model303EstimateDto
{
    public decimal VatCharged { get; set; }

    public decimal VatDeductible { get; set; }

    /// <summary>What was left to compensate from the quarters before.</summary>
    public decimal CreditApplied { get; set; }

    /// <summary>A negative result keeps its sign.</summary>
    public decimal Result { get; set; }

    public decimal ToSetAside { get; set; }
}

public class Model130EstimateDto
{
    public bool Required { get; set; }

    /// <summary>Only when it is not required.</summary>
    public Model130Exemption? Reason { get; set; }

    public decimal Payment { get; set; }

    /// <summary>Only when it is required.</summary>
    public Model130BoxesDto? Boxes { get; set; }
}

public class Model130BoxesDto
{
    public decimal Box03 { get; set; }

    public decimal Box04 { get; set; }

    public decimal Box05 { get; set; }

    public decimal Box06 { get; set; }

    public decimal Box07 { get; set; }

    public decimal Box13 { get; set; }

    public decimal Box14 { get; set; }

    public decimal Box15 { get; set; }

    public decimal Box19 { get; set; }
}

public class EstimateIncomeDto
{
    public Guid Id { get; set; }

    public string Number { get; set; } = null!;

    public string Customer { get; set; } = null!;

    public DateOnly AccrualDate { get; set; }

    public decimal Base { get; set; }

    public decimal VatAmount { get; set; }

    public decimal WithholdingAmount { get; set; }
}

public class EstimateExpenseDto
{
    public Guid Id { get; set; }

    public string Supplier { get; set; } = null!;

    public string Concept { get; set; } = null!;

    public DateOnly Date { get; set; }

    public decimal Base { get; set; }

    public decimal VatAmount { get; set; }

    /// <summary>What the expense takes off the model 303.</summary>
    public decimal DeductibleVat { get; set; }

    /// <summary>What the expense takes off the income in the model 130.</summary>
    public decimal IncomeTaxExpense { get; set; }
}
