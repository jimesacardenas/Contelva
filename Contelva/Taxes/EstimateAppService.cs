using System.ComponentModel.DataAnnotations;
using Contelva.Ledger;
using Contelva.Profiles;
using Contelva.Services;
using Contelva.Taxes.Engine;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories;

namespace Contelva.Taxes;

/// <summary>The estimates (RF-05 and RF-06). They are not stored: each request calculates them.</summary>
[Authorize]
[Route("api/app/estimates")]
public class EstimateAppService(
    IRepository<TaxProfile, Guid> profiles,
    IRepository<Income, Guid> incomes,
    IRepository<Expense, Guid> expenses) : ContelvaAppService
{
    [HttpGet("{year}/{quarter}/{model}")]
    public async Task<EstimateDto> GetAsync(
        int year,
        [Range(1, 4)] int quarter,
        [AllowedValues(303, 130)] int model)
    {
        CheckHasRules(year);

        var profile = await profiles.GetAsync(x => x.Year == year);
        var records = await GetRecordsAsync(year);
        var estimate = new EstimateDto { Year = year, Quarter = quarter, Model = model };

        if (model == 303)
        {
            var result = (await CalculateModel303Async(profile, records))[quarter - 1];
            estimate.Model303 = EstimateMapper.ToDto(result);
            AddRecords(estimate, records, result.IncomeIds, result.ExpenseIds);
        }
        else
        {
            var result = Model130.Calculate(
                profile.ToModel130Facts(), profile.PreviousYearNetIncome, records.IncomeEntries, records.ExpenseEntries)[quarter - 1];
            estimate.Model130 = ToDto(result);
            AddRecords(estimate, records, result.Boxes?.IncomeIds ?? [], result.Boxes?.ExpenseIds ?? []);
        }

        return estimate;
    }

    /// <summary>The first quarter starts from the last one of the year before, when the user has that year here.</summary>
    private async Task<IReadOnlyList<Model303Quarter>> CalculateModel303Async(TaxProfile profile, Records records)
    {
        var previousYear = profile.Year - 1;
        var previousProfile = await profiles.FindAsync(x => x.Year == previousYear);
        var previousLastQuarter = previousProfile is null
            ? null
            : new Model303Filing(
                (await CalculateModel303Async(previousProfile, await GetRecordsAsync(previousYear)))[^1].Result);

        return Model303.Calculate(
            profile.Year,
            records.IncomeEntries,
            records.ExpenseEntries,
            previousLastQuarter: previousLastQuarter,
            openingCredit: profile.OpeningVatCredit);
    }

    /// <summary>The records of the year that are not voided, newest first.</summary>
    private async Task<Records> GetRecordsAsync(int year)
    {
        var start = new DateOnly(year, 1, 1);
        var end = start.AddYears(1);

        var yearIncomes = await AsyncExecuter.ToListAsync((await incomes.GetQueryableAsync())
            .AsNoTracking()
            .Where(x => x.VoidedAt == null && x.AccrualDate >= start && x.AccrualDate < end)
            .OrderByDescending(x => x.AccrualDate)
            .ThenByDescending(x => x.IssueDate)
            .ThenByDescending(x => x.Number)
            .ThenBy(x => x.Id));
        var yearExpenses = await AsyncExecuter.ToListAsync((await expenses.GetQueryableAsync())
            .AsNoTracking()
            .Where(x => x.VoidedAt == null && x.Date >= start && x.Date < end)
            .OrderByDescending(x => x.Date)
            .ThenBy(x => x.Supplier)
            .ThenBy(x => x.Id));

        return new Records(yearIncomes, yearExpenses);
    }

    private static Model130EstimateDto ToDto(Model130Quarter quarter) => new()
    {
        Required = quarter.Status == Model130Status.Required,
        Reason = quarter.Status switch
        {
            Model130Status.Required => null,
            Model130Status.ExemptByWithholdings => Model130Exemption.ByWithholdings,
            Model130Status.ExemptByRefund => Model130Exemption.ByRefund,
            null => Model130Exemption.ActivityNotStarted,
            _ => throw new InvalidOperationException($"A quarter cannot have the status {quarter.Status}."),
        },
        Payment = quarter.Payment,
        Boxes = quarter.Boxes is null ? null : EstimateMapper.ToDto(quarter.Boxes),
    };

    private static void AddRecords(
        EstimateDto estimate, Records records, IEnumerable<Guid> incomeIds, IEnumerable<Guid> expenseIds)
    {
        var incomeSet = incomeIds.ToHashSet();
        var expenseSet = expenseIds.ToHashSet();

        estimate.Incomes = records.Incomes.Where(x => incomeSet.Contains(x.Id)).Select(x => new EstimateIncomeDto
        {
            Id = x.Id,
            Number = x.Number,
            Customer = x.Customer,
            AccrualDate = x.AccrualDate,
            Base = x.Base,
            VatAmount = x.VatAmount,
            WithholdingAmount = x.WithholdingAmount,
        }).ToList();
        estimate.Expenses = records.Expenses.Where(x => expenseSet.Contains(x.Id)).Select(x =>
        {
            var entry = ToEntry(x);
            return new EstimateExpenseDto
            {
                Id = x.Id,
                Supplier = x.Supplier,
                Concept = x.Concept,
                Date = x.Date,
                Base = x.Base,
                VatAmount = x.VatAmount,
                DeductibleVat = entry.DeductibleVat,
                IncomeTaxExpense = entry.IncomeTaxExpense,
            };
        }).ToList();
    }

    private static IncomeEntry ToEntry(Income income) =>
        new(income.Id, income.AccrualDate, income.Base, income.VatAmount, income.WithholdingAmount);

    private static ExpenseEntry ToEntry(Expense expense) =>
        new(expense.Id, expense.Date, expense.Base, expense.VatAmount, expense.VatDeductiblePct, expense.IncomeTaxDeductiblePct);

    /// <summary>The records of a year, and what the engine needs from them.</summary>
    private sealed class Records(List<Income> incomes, List<Expense> expenses)
    {
        public IReadOnlyList<Income> Incomes => incomes;

        public IReadOnlyList<Expense> Expenses => expenses;

        public IReadOnlyList<IncomeEntry> IncomeEntries { get; } = incomes.ConvertAll(ToEntry);

        public IReadOnlyList<ExpenseEntry> ExpenseEntries { get; } = expenses.ConvertAll(ToEntry);
    }
}
