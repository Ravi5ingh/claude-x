using System.Security.Claims;
using GymScheduler.Api.Data;
using GymScheduler.Api.Dtos;
using GymScheduler.Api.Models;
using GymScheduler.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymScheduler.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly TokenService _tokenService;

    public AuthController(AppDbContext db, TokenService tokenService)
    {
        _db = db;
        _tokenService = tokenService;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        var trainer = await _db.TrainerUsers.SingleOrDefaultAsync(t => t.Email == request.Email);
        if (trainer is null)
        {
            // Same error for unknown email vs bad password - don't leak which one was wrong.
            return Unauthorized(new { message = "Invalid email or password." });
        }

        var hasher = new PasswordHasher<TrainerUser>();
        var result = hasher.VerifyHashedPassword(trainer, trainer.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new { message = "Invalid email or password." });
        }

        var (token, expiresAtUtc) = _tokenService.CreateTrainerToken(trainer);
        return Ok(new LoginResponse(token, expiresAtUtc, trainer.Email));
    }

    [HttpPut("change-password")]
    [Authorize(Roles = "Trainer")]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
    {
        var trainerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);
        var trainer = await _db.TrainerUsers.SingleAsync(t => t.Id == trainerId);

        var hasher = new PasswordHasher<TrainerUser>();
        var verify = hasher.VerifyHashedPassword(trainer, trainer.PasswordHash, request.CurrentPassword);
        if (verify == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new { message = "Current password is incorrect." });
        }

        if (request.NewPassword.Length < 8)
        {
            return BadRequest(new { message = "New password must be at least 8 characters." });
        }

        trainer.PasswordHash = hasher.HashPassword(trainer, request.NewPassword);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
