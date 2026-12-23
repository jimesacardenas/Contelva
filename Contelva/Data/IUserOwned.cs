namespace Contelva.Data;

/// <summary>Data of one user. The database context never returns it to anybody else.</summary>
public interface IUserOwned
{
    Guid UserId { get; }
}
