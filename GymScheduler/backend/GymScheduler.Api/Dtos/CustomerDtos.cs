namespace GymScheduler.Api.Dtos;

public record CustomerDto(Guid Id, string Name, string? ContactInfo, DateTime CreatedAt, string PortalPath);

public record CreateCustomerRequest(string Name, string? ContactInfo);

public record UpdateCustomerRequest(string Name, string? ContactInfo);
