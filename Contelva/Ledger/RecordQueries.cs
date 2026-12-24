using Microsoft.EntityFrameworkCore;

namespace Contelva.Ledger;

/// <summary>What the lists and the estimates share: which records fall in a period, and in which order.</summary>
public static class RecordQueries
{
    /// <summary>The incomes accrued in a year, or in one of its quarters.</summary>
    public static IQueryable<Income> InPeriod(this IQueryable<Income> incomes, int year, int? quarter = null)
    {
        var (start, end) = Period(year, quarter);
        return incomes.Where(x => x.AccrualDate >= start && x.AccrualDate < end);
    }

    /// <summary>The expenses dated in a year, or in one of its quarters.</summary>
    public static IQueryable<Expense> InPeriod(this IQueryable<Expense> expenses, int year, int? quarter = null)
    {
        var (start, end) = Period(year, quarter);
        return expenses.Where(x => x.Date >= start && x.Date < end);
    }

    public static IQueryable<Income> NewestFirst(this IQueryable<Income> incomes) =>
        incomes.OrderByDescending(x => x.AccrualDate)
            .ThenByDescending(x => x.IssueDate)
            .ThenByDescending(x => x.Number)
            .ThenBy(x => x.Id);

    public static IQueryable<Expense> NewestFirst(this IQueryable<Expense> expenses) =>
        expenses.OrderByDescending(x => x.Date)
            .ThenBy(x => x.Supplier)
            .ThenBy(x => x.Id);

    /// <summary>
    /// Voids the record unless it already is. A single statement: of two simultaneous requests the second one
    /// changes nothing, instead of failing.
    /// </summary>
    public static Task MarkVoidedAsync<TRecord>(this IQueryable<TRecord> records, Guid id, DateTime now)
        where TRecord : class, IVoidable =>
        records.Where(x => x.Id == id && x.VoidedAt == null)
            .ExecuteUpdateAsync(update => update.SetProperty(x => x.VoidedAt, now));

    private static (DateOnly Start, DateOnly End) Period(int year, int? quarter)
    {
        var start = new DateOnly(year, quarter is { } number ? (number - 1) * 3 + 1 : 1, 1);
        return (start, start.AddMonths(quarter is null ? 12 : 3));
    }
}
