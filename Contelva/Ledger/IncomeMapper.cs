using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;

namespace Contelva.Ledger;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class IncomeMapper : MapperBase<Income, IncomeDto>
{
    public override partial IncomeDto Map(Income source);

    public override partial void Map(Income source, IncomeDto destination);
}
