namespace GymScheduler.Api.Dtos;

public record ProductDto(Guid Id, string Name, int SessionCount, decimal PriceGbp, bool IsActive, DateTime CreatedAt);

public record CreateProductRequest(string Name, int SessionCount, decimal PriceGbp);

public record UpdateProductRequest(string Name, int SessionCount, decimal PriceGbp, bool IsActive);
