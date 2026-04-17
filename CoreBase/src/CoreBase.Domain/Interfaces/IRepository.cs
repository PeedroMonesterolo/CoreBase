namespace CoreBase.Domain.Interfaces;

/// <summary>
/// Generic repository interface for Dapper-based data access
/// </summary>
/// <typeparam name="T">Entity type</typeparam>
public interface IRepository<T> where T : class
{
    /// <summary>
    /// Gets an entity by its ID
    /// </summary>
    Task<T?> GetByIdAsync(Guid id, Guid tenantId);

    /// <summary>
    /// Gets all entities for a tenant
    /// </summary>
    Task<IEnumerable<T>> GetAllAsync(Guid tenantId);

    /// <summary>
    /// Inserts a new entity
    /// </summary>
    Task<T> InsertAsync(T entity);

    /// <summary>
    /// Updates an existing entity
    /// </summary>
    Task<bool> UpdateAsync(T entity);

    /// <summary>
    /// Deletes an entity by ID (soft delete)
    /// </summary>
    Task<bool> DeleteAsync(Guid id, Guid tenantId);

    /// <summary>
    /// Executes a stored procedure with parameters
    /// </summary>
    Task<IEnumerable<TResult>> ExecuteStoredProcedureAsync<TResult>(string procedureName, object? parameters = null);

    /// <summary>
    /// Executes a stored procedure that returns multiple result sets
    /// </summary>
    Task<(IEnumerable<T1>, IEnumerable<T2>)> ExecuteStoredProcedureMultipleAsync<T1, T2>(string procedureName, object? parameters = null);

    /// <summary>
    /// Gets paginated results using a stored procedure
    /// </summary>
    Task<(IEnumerable<T> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize, string? filter = null, Guid tenantId = default);
}
