using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.ViewModels.Community.Admin
{
    public class NewsEditorViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите заголовок")]
        [StringLength(200, MinimumLength = 5,
            ErrorMessage = "Заголовок должен содержать от 5 до 200 символов")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите краткое описание")]
        [StringLength(500, MinimumLength = 10,
            ErrorMessage = "Описание должно содержать от 10 до 500 символов")]
        public string Summary { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите содержание новости")]
        [StringLength(30000, MinimumLength = 20,
            ErrorMessage = "Текст новости должен содержать от 20 до 30000 символов")]
        public string Content { get; set; } = string.Empty;

        [Required(ErrorMessage = "Выберите категорию")]
        [StringLength(80)]
        public string Category { get; set; } = "Объявления";

        [StringLength(500, ErrorMessage = "Ссылка слишком длинная")]
        [Url(ErrorMessage = "Введите корректный URL изображения")]
        public string? ImageUrl { get; set; }

        public bool IsPublished { get; set; }
        public bool IsPinned { get; set; }
    }
}