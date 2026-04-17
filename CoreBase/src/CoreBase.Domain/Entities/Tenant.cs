using CoreBase.Domain.Common;

namespace CoreBase.Domain.Entities;

/// <summary>
/// Tenant entity for multi-tenancy support
/// </summary>
public class Tenant : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Subdomain { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? SubscriptionExpiryDate { get; set; }
}
