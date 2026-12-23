using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;

namespace Contelva.Ledger;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class ExpenseMapper : MapperBase<Expense, ExpenseDto>
{
    public override partial ExpenseDto Map(Expense source);

    public override partial void Map(Expense source, ExpenseDto destination);
}
