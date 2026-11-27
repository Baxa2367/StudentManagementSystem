namespace StudentManagementSystem.ViewModels.Community
{
    public class ForumCommentItemViewModel
    {
        public int Id { get; set; }

        public int? ParentCommentId { get; set; }

        public string Content { get; set; } = string.Empty;

        public string Author { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}