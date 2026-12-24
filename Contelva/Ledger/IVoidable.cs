using Volo.Abp.Domain.Entities;

namespace Contelva.Ledger;

/// <summary>A record that is never edited or deleted, only voided.</summary>
public interface IVoidable : IEntity<Guid>
{
    DateTime? VoidedAt { get; }
}
