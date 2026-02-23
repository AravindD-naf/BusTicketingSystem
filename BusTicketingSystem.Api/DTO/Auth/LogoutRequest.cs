namespace BusTicketingSystem.Api.DTO.Auth;

public class LogoutRequest
{
    public string RefreshToken { get; set; } = default!;
}