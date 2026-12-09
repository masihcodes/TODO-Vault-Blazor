using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TODOs.API.DB;
using TODOs.Models.DOTs;
using TODOs.Models.Entities;
using TODOs.Models.Enums;

namespace TODOs.API.src.Services;


public interface IAuthService
{
    Task<AuthResDto?> LoginAsync(LoginDto loginData, CancellationToken ct);
    Task<AuthResDto?> RegisterAsync(RegisterDto registerData, CancellationToken ct);
    Task<UserResDto?> UpdateUserAsync(Guid userId, UpdateUserDto updateData, CancellationToken ct);
    Task<UserResDto?> DeleteUserAsync(Guid userId, CancellationToken ct);
    Task<UserResDto?> MeAsync(Guid userId, CancellationToken ct);
}



public class AuthService(Db db, IConfiguration config) : IAuthService
{
    public async Task<AuthResDto?> RegisterAsync(RegisterDto registerData, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(registerData.Email) || string.IsNullOrWhiteSpace(registerData.Password)) return null;

        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == registerData.Email, ct);
        if (user != null) return null;

        var newUser = new User
        {
            Id = Guid.CreateVersion7(),
            Name = registerData.Name,
            Email = registerData.Email,
            Password = "",
            Role = Role.User,
        };

        var hasher = new PasswordHasher<User>();
        newUser.Password = hasher.HashPassword(newUser, registerData.Password);

        db.Users.Add(newUser);
        await db.SaveChangesAsync(ct);

        return GenToken(newUser);
    }

    public async Task<AuthResDto?> LoginAsync(LoginDto loginData, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(loginData.Email) || string.IsNullOrWhiteSpace(loginData.Password))
            return null;

        User? res = await db.Users.FirstOrDefaultAsync(u => u.Email == loginData.Email, ct);
        if (res == null) return null;

        var hasher = new PasswordHasher<User>();
        var result = hasher.VerifyHashedPassword(res, res.Password, loginData.Password);

        if (result == PasswordVerificationResult.Success || result == PasswordVerificationResult.SuccessRehashNeeded)
            return GenToken(res);
        else
            return null;
    }

    public async Task<UserResDto?> UpdateUserAsync(Guid userId, UpdateUserDto updateData, CancellationToken ct)
    {
        var user = await db.Users.AsTracking().FirstOrDefaultAsync(u => u.Id == userId, ct);
        if (user == null) return null;

        if (!string.IsNullOrWhiteSpace(updateData.Name))
            user.Name = updateData.Name;

        if (!string.IsNullOrWhiteSpace(updateData.Email))
            user.Email = updateData.Email;

        if (!string.IsNullOrWhiteSpace(updateData.Password))
        {
            var hasher = new PasswordHasher<User>();
            user.Password = hasher.HashPassword(user, updateData.Password);
        }

        user.UpdatedAt = DateTime.UtcNow;

        db.Users.Update(user);
        await db.SaveChangesAsync(ct);

        return new UserResDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            UserRole = user.Role
        };
    }

    public async Task<UserResDto?> DeleteUserAsync(Guid userId, CancellationToken ct)
    {
        var user = await db.Users.AsTracking().FirstOrDefaultAsync(u => u.Id == userId, ct);
        if (user == null) return null;

        db.Users.Remove(user);
        await db.SaveChangesAsync(ct);

        return new UserResDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            UserRole = user.Role
        };
    }

    public async Task<UserResDto?> MeAsync(Guid userId, CancellationToken ct)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId, ct);
        if (user == null) return null;

        return new UserResDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            UserRole = user.Role,
            UserTODOsCount = await db.Todos.CountAsync(t => t.UserId == userId, ct)
        };
    }


    private AuthResDto GenToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var Claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        var expires = DateTime.UtcNow.AddMinutes(int.Parse(config["JWT:ExpireMinutes"]!));

        var token = new JwtSecurityToken(
            issuer: config["JWT:Issuer"],
            audience: config["JWT:Audience"],
            signingCredentials: creds,
            claims: Claims,
            expires: expires
        );

        return new AuthResDto
        {
            AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresIn = int.Parse(config["JWT:ExpireMinutes"]!),
            ExpiresAt = expires
        };
    }
}
