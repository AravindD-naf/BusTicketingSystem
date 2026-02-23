using BusTicketingSystem.Api.Context;
using BusTicketingSystem.Api.Interfaces.Repositories;
using BusTicketingSystem.Api.Models.Identity;
using Microsoft.EntityFrameworkCore;

namespace BusTicketingSystem.Api.Repository;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly AppDbContext _db;
    public RefreshTokenRepository(AppDbContext db) => _db = db;

    public Task<RefreshToken?> FindAsync(Guid userId, string token, CancellationToken ct = default) =>
        _db.RefreshTokens.FirstOrDefaultAsync(r => r.UserId == userId && r.Token == token, ct);

    public async Task AddAsync(RefreshToken token, CancellationToken ct = default)
    {
        await _db.RefreshTokens.AddAsync(token, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(RefreshToken token, CancellationToken ct = default)
    {
        _db.RefreshTokens.Update(token);
        await _db.SaveChangesAsync(ct);
    }

    public Task<ApplicationUser?> FindUserByRefreshTokenAsync(string token, CancellationToken ct = default) =>
        _db.Set<ApplicationUser>()
           .Include(u => u.RefreshTokens)
           .FirstOrDefaultAsync(u => u.RefreshTokens.Any(rt => rt.Token == token), ct);
}