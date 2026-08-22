namespace GymScheduler.Api.Dtos;

public record LoginRequest(string Email, string Password);

public record LoginResponse(string Token, DateTime ExpiresAtUtc, string Email);

public record ChangePasswordRequest(string CurrentPassword, string NewPassword);
