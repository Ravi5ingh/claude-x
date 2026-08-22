namespace GymScheduler.Api.Models;

/// <summary>
/// A gym customer. Customer.Id is a v4 GUID and doubles as the public portal
/// identifier (https://.../portal/{Id}) - it is never sequential, so it is not
/// guessable, but anyone holding the link has standing read access to this
/// customer's status. Static per customer in v1 (no rotation).
/// </summary>
public class Customer
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public required string Name { get; set; }

    public string? ContactInfo { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<GymSession> Sessions { get; set; } = new();

    public List<Payment> Payments { get; set; } = new();
}
