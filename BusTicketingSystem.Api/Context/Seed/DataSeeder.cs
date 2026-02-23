using BusTicketingSystem.Api.Models.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BusTicketingSystem.Api.Context.Seed;

public static class DataSeeder
{
    public static async Task SeedAsync(IServiceProvider sp)
    {
        using var scope = sp.CreateScope();
        var roleMgr = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
        var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();

        // Roles
        foreach (var role in new[] { "Admin", "User" })
        {
            if (!await roleMgr.RoleExistsAsync(role))
                await roleMgr.CreateAsync(new ApplicationRole(role));
        }

        // Admin
        var adminEmail = "admin@bus.local";
        var admin = await userMgr.FindByEmailAsync(adminEmail);
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                Email = adminEmail,
                UserName = adminEmail,
                FullName = "System Administrator",
                EmailConfirmed = true
            };
            await userMgr.CreateAsync(admin, "Admin@1234!");
            await userMgr.AddToRoleAsync(admin, "Admin");
        }

        // Demo User
        var userEmail = "user@bus.local";
        var user = await userMgr.FindByEmailAsync(userEmail);
        if (user is null)
        {
            user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                Email = userEmail,
                UserName = userEmail,
                FullName = "Demo User",
                EmailConfirmed = true
            };
            await userMgr.CreateAsync(user, "User@1234!");
            await userMgr.AddToRoleAsync(user, "User");
        }
    }
}