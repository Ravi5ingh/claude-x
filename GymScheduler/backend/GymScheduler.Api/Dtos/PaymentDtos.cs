namespace GymScheduler.Api.Dtos;

public record PaymentDto(Guid Id, Guid CustomerId, string CustomerName, Guid? ProductId, string? ProductName, decimal AmountGbp, DateTime Date, string? Notes);

public record CreatePaymentRequest(Guid CustomerId, Guid? ProductId, decimal AmountGbp, DateTime Date, string? Notes);
