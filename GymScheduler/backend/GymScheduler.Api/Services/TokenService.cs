using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GymScheduler.Api.Models;
using Microsoft.IdentityModel.Tokens;

namespace GymScheduler.Api.Services;

public class TokenService
{
    private readonly IConfiguration _config;

    public TokenService(IConfiguration config)
    {
        _config = config;
    }

    public (string Token, DateTime ExpiresAtUtc) CreateTrainerToken(TrainerUser trainer)
    {
        var jwtSection = _config.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JwtKey"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var expirySeconds = jwtSection.GetValue<int?>("ExpirySeconds") ?? 86400;
        var expiresAtUtc = DateTime.UtcNow.AddSeconds(expirySeconds);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, trainer.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, trainer.Email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.Role, "Trainer"),
        };

        var token = new JwtSecurityToken(
            issuer: jwtSection["Issuer"],
            audience: jwtSection["Audience"],
            claims: claims,
            expires: expiresAtUtc,
            signingCredentials: creds);

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAtUtc);
    }
}
