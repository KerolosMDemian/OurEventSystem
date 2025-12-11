using Microsoft.AspNetCore.Identity;

namespace OurEventSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        
        public string FullName { get; set; }
        public string QRToken { get; set; } = Guid.NewGuid().ToString("N");
        public bool HasAttended { get; set; } = false;
        public string? MarkedByUserId { get; set; }

        // optional navigation property
        public ApplicationUser? MarkedByUser { get; set; }

    }
}
