namespace GymScheduler.Api.Models;

/// <summary>
/// The only login-capable account type in v1. There is exactly one trainer.
/// Customers never get a password - they access their data via an unguessable
/// GUID link (see Customer.Id) instead.
/// </summary>
public class TrainerUser
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public required string Email { get; set; }

    /// <summary>PBKDF2 hash produced by Microsoft.AspNetCore.Identity.PasswordHasher&lt;T&gt;. Never store plaintext.</summary>
    public required string PasswordHash { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
