
using Microsoft.AspNetCore.Identity;

namespace StudentManagementSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string? Specialty { get; set; }

        public string? ProfileImagePath { get; set; }

        public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;
    }
}