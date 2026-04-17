namespace CoreBase.Domain.Interfaces;

/// <summary>
/// Service interface for password hashing operations
/// </summary>
public interface IPasswordHasher
{
    /// <summary>
    /// Hashes a password with a generated salt
    /// </summary>
    /// <returns>Tuple containing (hash, salt)</returns>
    (string Hash, string Salt) HashPassword(string password);

    /// <summary>
    /// Verifies a password against a stored hash
    /// </summary>
    bool VerifyPassword(string password, string storedHash, string salt);
}
