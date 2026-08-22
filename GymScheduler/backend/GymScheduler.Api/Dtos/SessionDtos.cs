namespace GymScheduler.Api.Dtos;

public record GymSessionDto(Guid Id, Guid CustomerId, string CustomerName, DateTime Date, string? Notes);

public record CreateSessionRequest(Guid CustomerId, DateTime Date, string? Notes);
