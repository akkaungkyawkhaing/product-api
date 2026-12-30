using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ProductApi.Data;
using ProductApi.Dtos;
using ProductApi.Models;

namespace ProductApi.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        app.MapPost("/auth/register", async (AuthRequest request, AppDbContext db, PasswordHasher<User> hasher) =>
        {
            if (string.IsNullOrWhiteSpace(request.Email) || request.Password.Length < 8)
                return Results.BadRequest("Email is required and password must be at least 8 characters.");

            var email = request.Email.Trim().ToLowerInvariant();
            if (await db.Users.AnyAsync(u => u.Email == email))
                return Results.Conflict("Email already registered.");

            var user = new User { Email = email };
            user.PasswordHash = hasher.HashPassword(user, request.Password);
            db.Users.Add(user);
            await db.SaveChangesAsync();

            return Results.Created($"/auth/users/{user.Id}", new { user.Id, user.Email });
        });

        app.MapPost("/auth/login", async (AuthRequest request, AppDbContext db, PasswordHasher<User> hasher) =>
        {
            var email = request.Email.Trim().ToLowerInvariant();
            var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user is null ||
                hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
            {
                app.Logger.LogWarning("Failed login attempt for {Email}", email);
                return Results.Unauthorized();
            }

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = app.Configuration["Jwt:Key"]!;
            var token = new JwtSecurityToken(
                issuer: app.Configuration["Jwt:Issuer"],
                audience: app.Configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                    SecurityAlgorithms.HmacSha256));

            return Results.Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token) });
        });

        app.MapGet("/auth/me", (ClaimsPrincipal principal) =>
        {
            var email = principal.FindFirst(ClaimTypes.Email)?.Value
                ?? principal.FindFirst(JwtRegisteredClaimNames.Email)?.Value;
            return Results.Ok(new { email });
        }).RequireAuthorization();
    }
}