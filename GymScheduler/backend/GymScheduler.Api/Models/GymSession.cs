namespace GymScheduler.Api.Models;

/// <summary>A single training session the trainer recorded for a customer.</summary>
public class GymSession
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public DateTime Date { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
