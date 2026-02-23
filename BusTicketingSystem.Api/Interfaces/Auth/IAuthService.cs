using BusTicketingSystem.Api.DTO.Auth;
using Microsoft.AspNetCore.Identity.Data;

using AuthResponse = BusTicketingSystem.Api.DTO.Auth.AuthResponse;
using RegisterRequest = BusTicketingSystem.Api.DTO.Auth.RegisterRequest;
using LoginRequest = BusTicketingSystem.Api.DTO.Auth.LoginRequest;
using RefreshTokenRequest = BusTicketingSystem.Api.DTO.Auth.RefreshTokenRequest;
using LogoutRequest = BusTicketingSystem.Api.DTO.Auth.LogoutRequest;



namespace BusTicketingSystem.Api.Interfaces.Auth;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<AuthResponse> RefreshAsync(RefreshTokenRequest request, CancellationToken ct = default);
    Task LogoutAsync(LogoutRequest request, CancellationToken ct = default);
}


