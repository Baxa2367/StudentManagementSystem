using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.ViewModels.Community
{
    public class AddForumCommentViewModel
    {
        public int ForumPostId { get; set; }

        public int? ParentCommentId { get; set; }

        [Required(ErrorMessage = "Введите текст комментария")]
        [StringLength(3000, MinimumLength = 2,
            ErrorMessage = "Комментарий должен содержать от 2 до 3000 символов")]
        public string Content { get; set; } = string.Empty;
    }
}