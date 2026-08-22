namespace GymScheduler.Api.Models;

/// <summary>A payment the trainer recorded manually for a customer.</summary>
public class Payment
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CustomerId { get; set; }
    public Customer? Customer { get; set; }

    /// <summary>Optional link to the product purchased, used to compute remaining session credits.</summary>
    public Guid? ProductId { get; set; }
    public Product? Product { get; set; }

    public decimal AmountGbp { get; set; }

    public DateTime Date { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
