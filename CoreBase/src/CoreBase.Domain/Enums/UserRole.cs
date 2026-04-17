namespace CoreBase.Domain.Enums;

/// <summary>
/// Available user roles in the system
/// </summary>
public enum UserRole
{
    Admin = 1,
    User = 2,
    Manager = 3,
    Guest = 4
}

/// <summary>
/// Status of a user account
/// </summary>
public enum UserStatus
{
    Active = 1,
    Inactive = 2,
    Suspended = 3,
    PendingVerification = 4
}
