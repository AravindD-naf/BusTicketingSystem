using Microsoft.AspNetCore.Identity;


namespace BusTicketingSystem.Api.Models.Identity
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public string? FullName { get; set; }
        public string? PreferredLanguage { get; set; }
        public bool MarketingOptIn { get; set; }

        // Navigation
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

    }
}
