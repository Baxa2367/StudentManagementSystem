
namespace StudentManagementSystem.ViewModels
{
    public class StudentListViewModel
    {
        public string Id { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? Specialty { get; set; }

        public string? ProfileImagePath { get; set; }

        public DateTime? CreatedAt { get; set; }

        public string FullName => $"{FirstName} {LastName}";

        public bool IsLocked { get; set; }
    }
}