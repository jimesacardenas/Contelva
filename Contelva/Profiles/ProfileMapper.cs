using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;

namespace Contelva.Profiles;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class ProfileMapper : MapperBase<TaxProfile, ProfileDto>
{
    public override partial ProfileDto Map(TaxProfile source);

    public override partial void Map(TaxProfile source, ProfileDto destination);
}
