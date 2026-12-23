namespace Contelva.Taxes.Engine;

/// <summary>What the engine needs from an income that has not been voided.</summary>
public record IncomeEntry(
    Guid Id,
    DateOnly AccrualDate,
    decimal Base,
    decimal VatAmount,
    decimal WithholdingAmount);

/// <summary>What the engine needs from an expense that has not been voided.</summary>
public record ExpenseEntry(
    Guid Id,
    DateOnly Date,
    decimal Base,
    decimal VatAmount,
    decimal VatDeductiblePct,
    decimal IncomeTaxDeductiblePct)
{
    /// <summary>The VAT that the model 303 deducts. What is left of it is an expense in the model 130.</summary>
    public decimal DeductibleVat => Amounts.PercentageOf(VatAmount, VatDeductiblePct);

    /// <summary>What the model 130 takes off the income: the base and the VAT that is not deducted.</summary>
    public decimal IncomeTaxExpense =>
        Amounts.PercentageOf(Base + VatAmount - DeductibleVat, IncomeTaxDeductiblePct);
}

public static class Quarters
{
    /// <summary>The quarter, from 1 to 4, that a date belongs to.</summary>
    public static int Of(DateOnly date) => (date.Month + 2) / 3;
}
