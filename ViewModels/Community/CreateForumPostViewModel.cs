using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.ViewModels.Community
{
    public class CreateForumPostViewModel
    {
        [Required(ErrorMessage = "Введите заголовок")]
        [StringLength(200, MinimumLength = 5,
            ErrorMessage = "Заголовок должен содержать от 5 до 200 символов")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите текст обсуждения")]
        [StringLength(10000, MinimumLength = 10,
            ErrorMessage = "Текст должен содержать от 10 до 10000 символов")]
        public string Content { get; set; } = string.Empty;

        [Required(ErrorMessage = "Выберите категорию")]
        public string Category { get; set; } = "Общие вопросы";
    }
}