using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using BusTicketingSystem.Api.Configuration;
using BusTicketingSystem.Api.DTO.Auth;
using BusTicketingSystem.Api.DTO.Users;
using BusTicketingSystem.Api.Interfaces.Auth;
using BusTicketingSystem.Api.Interfaces.Repositories;
using BusTicketingSystem.Api.Models.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace BusTicketingSystem.Api.Services.Auth;

public class JwtTokenService : IJwtTokenService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IRefreshTokenRepository _refreshRepo;
    private readonly JwtOptions _opts;

    public JwtTokenService(
        UserManager<ApplicationUser> userManager,
        IRefreshTokenRepository refreshRepo,
        IOptions<JwtOptions> opts)
    {
        _userManager = userManager;
        _refreshRepo = refreshRepo;
        _opts = opts.Value;
    }

    public async Task<AuthResponse> GenerateTokensAsync(ApplicationUser user, CancellationToken ct = default)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var handler = new JwtSecurityTokenHandler();
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_opts.SigningKey));

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.UserName ?? user.Email!)
        };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var token = new JwtSecurityToken(
            issuer: _opts.Issuer,
            audience: _opts.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_opts.AccessTokenMinutes),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        );

        var accessToken = handler.WriteToken(token);

        var refresh = new RefreshToken
        {
            UserId = user.Id,
            Token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)),
            ExpiresUtc = DateTime.UtcNow.AddDays(_opts.RefreshTokenDays),
            CreatedUtc = DateTime.UtcNow
        };

        await _refreshRepo.AddAsync(refresh, ct);

        return new AuthResponse
        {
            AccessToken = accessToken,
            RefreshToken = refresh.Token,
            ExpiresAtUtc = token.ValidTo,
            User = new UserDto
            {
                Id = user.Id,
                Email = user.Email!,
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber,
                Roles = roles.ToArray()
            }
        };
    }

    public async Task<string> RotateRefreshTokenAsync(ApplicationUser user, string refreshToken, CancellationToken ct = default)
    {
        var existing = await _refreshRepo.FindAsync(user.Id, refreshToken, ct);
        if (existing is null || !existing.IsActive)
            throw new SecurityTokenException("Invalid refresh token");

        existing.RevokedUtc = DateTime.UtcNow;
        existing.ReplacedByToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

        var newToken = new RefreshToken
        {
            UserId = user.Id,
            Token = existing.ReplacedByToken,
            ExpiresUtc = DateTime.UtcNow.AddDays(_opts.RefreshTokenDays),
            CreatedUtc = DateTime.UtcNow
        };

        await _refreshRepo.UpdateAsync(existing, ct);
        await _refreshRepo.AddAsync(newToken, ct);
        return newToken.Token;
    }

    public async Task RevokeRefreshTokenAsync(ApplicationUser user, string refreshToken, CancellationToken ct = default)
    {
        var existing = await _refreshRepo.FindAsync(user.Id, refreshToken, ct);
        if (existing is null || !existing.IsActive) return;

        existing.RevokedUtc = DateTime.UtcNow;
        await _refreshRepo.UpdateAsync(existing, ct);
    }
}
