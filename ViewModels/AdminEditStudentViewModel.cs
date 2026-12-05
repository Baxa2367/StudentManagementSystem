
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace StudentManagementSystem.ViewModels
{
    public class AdminEditStudentViewModel
    {
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите имя")]
        [StringLength(50, MinimumLength = 2)]
        [Display(Name = "Имя")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите фамилию")]
        [StringLength(50, MinimumLength = 2)]
        [Display(Name = "Фамилия")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите Email")]
        [EmailAddress(ErrorMessage = "Некорректный Email")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Некорректный номер телефона")]
        [Display(Name = "Телефон")]
        public string? PhoneNumber { get; set; }

        [StringLength(100, ErrorMessage = "Специальность не должна превышать 100 символов")]
        [Display(Name = "Специальность")]
        public string? Specialty { get; set; }

        [Display(Name = "Фотография профиля")]
        public IFormFile? ProfileImage { get; set; }

        [BindNever]
        public string? ProfileImagePath { get; set; }

        public bool IsLocked { get; set; }
    }
}
