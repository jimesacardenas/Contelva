using Contelva.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Users;

namespace Contelva.Ledger;

[Authorize]
[Route("api/app/expenses")]
public class ExpenseAppService(IRepository<Expense, Guid> expenses) : ContelvaAppService
{
    /// <summary>The expenses dated in the period, voided ones included, newest first.</summary>
    [HttpGet]
    public async Task<PagedResultDto<ExpenseDto>> GetListAsync(GetExpensesDto input)
    {
        var year = input.Year!.Value;
        CheckHasRules(year);

        var query = (await expenses.GetQueryableAsync()).AsNoTracking().InPeriod(year, input.Quarter);

        var total = await AsyncExecuter.CountAsync(query);
        var page = await AsyncExecuter.ToListAsync(query
            .NewestFirst()
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount));

        return new PagedResultDto<ExpenseDto>(total, ObjectMapper.Map<List<Expense>, List<ExpenseDto>>(page));
    }

    [HttpPost]
    public async Task<ExpenseDto> CreateAsync(CreateExpenseDto input)
    {
        var expense = new Expense(
            GuidGenerator.Create(),
            CurrentUser.GetId(),
            input.Supplier!,
            input.Date!.Value,
            input.Concept!,
            input.Base!.Value,
            input.VatAmount!.Value,
            input.VatDeductiblePct ?? 100,
            input.IncomeTaxDeductiblePct ?? 100);
        CheckHasRules(expense.Date.Year);

        await expenses.InsertAsync(expense, autoSave: true);

        return ObjectMapper.Map<Expense, ExpenseDto>(expense);
    }

    /// <summary>A voided expense stops counting and stays visible.</summary>
    [HttpPost("{id}/void")]
    public async Task<ExpenseDto> VoidAsync(Guid id)
    {
        await (await expenses.GetQueryableAsync()).MarkVoidedAsync(id, Clock.Now);

        // The user filter applies to both queries, so the expense of somebody else is a 404.
        var expense = await expenses.GetAsync(id);

        return ObjectMapper.Map<Expense, ExpenseDto>(expense);
    }
}
