namespace GymScheduler.Api.Dtos;

public record PortalSessionDto(DateTime Date, string? Notes);

public record PortalPaymentDto(decimal AmountGbp, DateTime Date, string? ProductName);

/// <summary>What the customer sees at /portal/{guid}. No PII beyond what the trainer entered, no other customers' data.</summary>
public record PortalStatusDto(
    string Name,
    int TotalSessionsAttended,
    decimal TotalPaidGbp,
    int SessionsPurchased,
    int SessionsRemaining,
    List<PortalSessionDto> Sessions,
    List<PortalPaymentDto> Payments);
