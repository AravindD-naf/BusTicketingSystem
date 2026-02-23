using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using BusTicketingSystem.Api.Context;

namespace BusTicketingSystem.Tests.Integration
{
    /// <summary>
    /// Spins up your API for integration tests with:
    /// - Environment = "Testing"
    /// - In-memory SQLite for EF Core
    /// - In-memory JWT config (Issuer, Audience, SigningKey)
    /// </summary>
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        private SqliteConnection _connection = default!;

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            // 1) Run the app in a separate environment named "Testing"
            builder.UseEnvironment("Testing");

            // 2) Provide JWT config for tests so Program.cs doesn't throw about missing SigningKey
            builder.ConfigureAppConfiguration((context, config) =>
            {
                var testOverrides = new Dictionary<string, string?>
                {
                    ["Jwt:Issuer"] = "BusTicketingSystem.Tests",
                    ["Jwt:Audience"] = "BusTicketingSystem.TestsClient",
                    // Use a long value (64+ chars is a good practice)
                    ["Jwt:SigningKey"] =
                        "/A3*~q]7S9gw(Y*(^(pO>tBw^POr@rG(~o&dd_pi$46ys4/9#a,:mV\"#{.mroD+y"
                };

                // Add on top of appsettings.json
                config.AddInMemoryCollection(testOverrides);
            });

            builder.ConfigureServices(services =>
            {
                // 3) Ensure only the test provider (SQLite) is registered for AppDbContext
                services.RemoveAll<DbContextOptions<AppDbContext>>();
                var regs = services.Where(s =>
                    s.ServiceType == typeof(AppDbContext) ||
                    s.ServiceType == typeof(DbContextOptions<AppDbContext>))
                    .ToList();
                foreach (var r in regs) services.Remove(r);

                // 4) Add SQLite in-memory as the database for tests
                _connection = new SqliteConnection("Filename=:memory:");
                _connection.Open();

                services.AddDbContext<AppDbContext>(opt => opt.UseSqlite(_connection));

                // 5) Build provider & ensure schema exists
                var sp = services.BuildServiceProvider();
                using var scope = sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                db.Database.EnsureDeleted();
                db.Database.EnsureCreated();
            });
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            _connection?.Dispose();
        }
    }
}