namespace BusTicketingSystem.Api.DTO.Users;

public class UserDto
{
    public Guid Id { get; set; }
    public string Email { get; set; } = default!;
    public string? FullName { get; set; }
    public string? PhoneNumber { get; set; }
    public string[] Roles { get; set; } = Array.Empty<string>();
}
