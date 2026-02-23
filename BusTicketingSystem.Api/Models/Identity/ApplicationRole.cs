using Microsoft.AspNetCore.Identity;

namespace BusTicketingSystem.Api.Models.Identity
{
    public class ApplicationRole : IdentityRole<Guid>
    {
        public ApplicationRole() { }
        public ApplicationRole(string roleName) : base(roleName) { }

    }
}
