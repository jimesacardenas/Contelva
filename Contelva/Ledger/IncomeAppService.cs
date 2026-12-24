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

        var query = (await incomes.GetQueryableAsync()).AsNoTracking().InPeriod(year, input.Quarter);

        var total = await AsyncExecuter.CountAsync(query);
        var page = await AsyncExecuter.ToListAsync(query
            .NewestFirst()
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
        await (await incomes.GetQueryableAsync()).MarkVoidedAsync(id, Clock.Now);

        // The user filter applies to both queries, so the income of somebody else is a 404.
        var income = await incomes.GetAsync(id);

        return ObjectMapper.Map<Income, IncomeDto>(income);
    }
}
