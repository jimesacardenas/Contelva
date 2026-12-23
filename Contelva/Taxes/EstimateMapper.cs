using Contelva.Taxes.Engine;
using Riok.Mapperly.Abstractions;

namespace Contelva.Taxes;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
internal static partial class EstimateMapper
{
    public static partial Model303EstimateDto ToDto(Model303Quarter quarter);

    public static partial Model130BoxesDto ToDto(Model130Boxes boxes);
}
