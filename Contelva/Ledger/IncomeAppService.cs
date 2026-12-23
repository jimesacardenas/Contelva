using Contelva.Data;
using Contelva.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Users;

namespace Contelva.Ledger;

[Authorize]
[Route("api/app/incomes")]
public class IncomeAppService(IRepository<Income, Guid> incomes) : ContelvaAppService
{
    /// <summary>The incomes accrued in the period, voided ones included, newest first.</summary>
    [HttpGet]
    public async Task<PagedResultDto<IncomeDto>> GetListAsync(GetIncomesDto input)
    {
        var year = input.Year!.Value;
        CheckHasRules(year);

        var firstMonth = input.Quarter is { } quarter ? (quarter - 1) * 3 + 1 : 1;
        var start = new DateOnly(year, firstMonth, 1);
        var end = start.AddMonths(input.Quarter is null ? 12 : 3);

        var query = (await incomes.GetQueryableAsync()).AsNoTracking().Where(x => x.AccrualDate >= start && x.AccrualDate < end);

        var total = await AsyncExecuter.CountAsync(query);
        var page = await AsyncExecuter.ToListAsync(query
            .OrderByDescending(x => x.AccrualDate)
            .ThenByDescending(x => x.IssueDate)
            .ThenByDescending(x => x.Number)
            .ThenBy(x => x.Id)
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount));

        return new PagedResultDto<IncomeDto>(total, ObjectMapper.Map<List<Income>, List<IncomeDto>>(page));
    }

    [HttpPost]
    public async Task<IncomeDto> CreateAsync(CreateIncomeDto input)
    {
        if (input.VatRate == 0)
        {
            throw new BusinessException(IncomeErrorCodes.WithoutVat);
        }

        var income = new Income(
            GuidGenerator.Create(),
            CurrentUser.GetId(),
            input.Number!,
            input.Customer!,
            input.IssueDate!.Value,
            input.OperationDate,
            input.Base!.Value,
            input.VatRate!.Value,
            input.WithholdingRate!.Value);
        CheckHasRules(income.AccrualDate.Year);

        try
        {
            await incomes.InsertAsync(income, autoSave: true);
        }
        catch (DbUpdateException exception) when (exception.IsUniqueViolation())
        {
            throw new BusinessException(IncomeErrorCodes.NumberInUse, innerException: exception)
                .WithData("Number", income.Number)
                .WithData("Year", income.IssueYear);
        }

        return ObjectMapper.Map<Income, IncomeDto>(income);
    }

    /// <summary>A voided income stops counting, stays visible and frees its number.</summary>
    [HttpPost("{id}/void")]
    public async Task<IncomeDto> VoidAsync(Guid id)
    {
        // A single statement: of two simultaneous requests the second one changes nothing, instead of failing.
        var now = Clock.Now;
        await (await incomes.GetQueryableAsync())
            .Where(x => x.Id == id && x.VoidedAt == null)
            .ExecuteUpdateAsync(update => update.SetProperty(x => x.VoidedAt, now));

        // The user filter applies to both queries, so the income of somebody else is a 404.
        var income = await incomes.GetAsync(id);

        return ObjectMapper.Map<Income, IncomeDto>(income);
    }
}
