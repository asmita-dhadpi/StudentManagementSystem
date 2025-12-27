using Microsoft.AspNetCore.Identity;

namespace SchoolManagementSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        // Personal Info
        public string? FirstName { get; set; }
        public string? LastName { get; set; }

        // Status
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;

        // Audit Info
        public string? CreatedByUserId { get; set; }
        public DateTime? CreatedOn { get; set; } = DateTime.UtcNow;

        public string? ModifiedByUserId { get; set; }
        public DateTime? ModifiedOn { get; set; }
    }
}
