namespace StudentManagementSystem.ViewModels.Community
{
    public class ForumPostDetailsViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public string Author { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public bool IsPinned { get; set; }

        public bool IsLocked { get; set; }

        public int CommentsCount { get; set; }

        public int ReactionsCount { get; set; }

        public bool IsLikedByCurrentUser { get; set; }

        public List<ForumCommentItemViewModel> Comments { get; set; } = new();
    }
}