using BusTicketingSystem.Api.Models.Identity;
using BusTicketingSystem.Api.DTO.Auth;

namespace BusTicketingSystem.Api.Interfaces.Auth;

public interface IJwtTokenService
{
    Task<AuthResponse> GenerateTokensAsync(ApplicationUser user, CancellationToken ct = default);
    Task<string> RotateRefreshTokenAsync(ApplicationUser user, string refreshToken, CancellationToken ct = default);
    Task RevokeRefreshTokenAsync(ApplicationUser user, string refreshToken, CancellationToken ct = default);
}