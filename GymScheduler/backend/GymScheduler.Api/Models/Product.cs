namespace GymScheduler.Api.Models;

/// <summary>A purchasable package, e.g. "4 sessions for 210 pounds".</summary>
public class Product
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public required string Name { get; set; }

    public int SessionCount { get; set; }

    public decimal PriceGbp { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
