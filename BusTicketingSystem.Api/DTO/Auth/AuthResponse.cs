using BusTicketingSystem.Api.DTO.Users;

namespace BusTicketingSystem.Api.DTO.Auth;

public class AuthResponse
{
    public string AccessToken { get; set; } = default!;
    public string RefreshToken { get; set; } = default!;
    public DateTime ExpiresAtUtc { get; set; }
    public UserDto User { get; set; } = default!;
}