namespace CoreBase.Domain.Interfaces;

/// <summary>
/// Unit of Work pattern interface for managing database transactions
/// </summary>
public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// Gets the user repository
    /// </summary>
    IRepository<Entities.User> Users { get; }

    /// <summary>
    /// Gets the tenant repository
    /// </summary>
    IRepository<Entities.Tenant> Tenants { get; }

    /// <summary>
    /// Begins a new transaction
    /// </summary>
    Task BeginTransactionAsync();

    /// <summary>
    /// Commits the current transaction
    /// </summary>
    Task CommitAsync();

    /// <summary>
    /// Rolls back the current transaction
    /// </summary>
    Task RollbackAsync();
}
