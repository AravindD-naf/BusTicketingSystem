using BusTicketingSystem.Api.Models.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BusTicketingSystem.Api.Context.Configurations
{
    public class ApplicationUserConfiguration
    {

        public void Configure(EntityTypeBuilder<ApplicationUser> b)
        {
            b.Property(u => u.FullName).HasMaxLength(100);
            b.Property(u => u.PreferredLanguage).HasMaxLength(10);
        }

    }
}
