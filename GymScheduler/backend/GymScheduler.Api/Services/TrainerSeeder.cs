using System.Security.Cryptography;
using GymScheduler.Api.Data;
using GymScheduler.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GymScheduler.Api.Services;

/// <summary>
/// Seeds exactly one trainer account on first run. There is no public registration
/// endpoint - this is the only way a trainer account gets created in v1.
/// </summary>
public static class TrainerSeeder
{
    public static async Task SeedAsync(AppDbContext db, ILogger logger)
    {
        if (await db.TrainerUsers.AnyAsync())
        {
            return;
        }

        var email = "trainer@gymscheduler.local";
        var password = GenerateStrongPassword();

        var hasher = new PasswordHasher<TrainerUser>();
        var trainer = new TrainerUser
        {
            Email = email,
            PasswordHash = string.Empty,
        };
        trainer.PasswordHash = hasher.HashPassword(trainer, password);

        db.TrainerUsers.Add(trainer);
        await db.SaveChangesAsync();

        logger.LogWarning(
            "==================================================================\n" +
            "  SEEDED TRAINER ACCOUNT (shown once - store it, then change it)\n" +
            "  Email:    {Email}\n" +
            "  Password: {Password}\n" +
            "  Change it via PUT /api/auth/change-password once logged in.\n" +
            "==================================================================",
            email, password);
    }

    private static string GenerateStrongPassword()
    {
        // 16 random bytes -> base64, then trim to a clean alnum+symbol string.
        const string alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789!@#$%";
        var bytes = RandomNumberGenerator.GetBytes(20);
        var chars = new char[20];
        for (var i = 0; i < bytes.Length; i++)
        {
            chars[i] = alphabet[bytes[i] % alphabet.Length];
        }
        return new string(chars);
    }
}
