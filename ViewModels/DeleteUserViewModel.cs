
using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.ViewModels
{
    public class DeleteUserViewModel
    {
        [Required]
        public string Id { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
    }
}