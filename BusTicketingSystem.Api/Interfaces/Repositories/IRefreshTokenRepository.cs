using BusTicketingSystem.Api.Models.Identity;

namespace BusTicketingSystem.Api.Interfaces.Repositories;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> FindAsync(Guid userId, string token, CancellationToken ct = default);
    Task AddAsync(RefreshToken token, CancellationToken ct = default);
    Task UpdateAsync(RefreshToken token, CancellationToken ct = default);
    Task<ApplicationUser?> FindUserByRefreshTokenAsync(string token, CancellationToken ct = default);
}