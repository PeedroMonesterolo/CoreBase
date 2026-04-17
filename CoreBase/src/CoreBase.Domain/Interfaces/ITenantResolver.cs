namespace CoreBase.Domain.Interfaces;

/// <summary>
/// Service interface for tenant resolution in multi-tenancy scenarios
/// </summary>
public interface ITenantResolver
{
    /// <summary>
    /// Resolves the current tenant from HTTP context (header or subdomain)
    /// </summary>
    Task<Guid> ResolveTenantIdAsync();

    /// <summary>
    /// Gets the current tenant ID from the execution context
    /// </summary>
    Guid GetCurrentTenantId();

    /// <summary>
    /// Sets the tenant ID for the current execution context
    /// </summary>
    void SetTenantId(Guid tenantId);
}
