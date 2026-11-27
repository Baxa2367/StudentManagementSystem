
namespace StudentManagementSystem.ViewModels.Community
{
    public class CommunityIndexViewModel
    {
        public List<NewsItemViewModel> News { get; set; } = new();

        public List<ForumPostItemViewModel> ForumPosts { get; set; } = new();

        public List<EventItemViewModel> Events { get; set; } = new();

        public int TotalNews { get; set; }

        public int TotalDiscussions { get; set; }

        public int TotalComments { get; set; }

        public int TotalEvents { get; set; }
    }

    public class NewsItemViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string Author { get; set; } = string.Empty;
        public DateTime PublishedAt { get; set; }
        public bool IsPinned { get; set; }
    }

    public class ForumPostItemViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public int CommentsCount { get; set; }
        public int ReactionsCount { get; set; }
        public bool IsPinned { get; set; }
        public bool IsLocked { get; set; }
    }

    public class EventItemViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Location { get; set; }
        public DateTime StartsAt { get; set; }
        public DateTime? EndsAt { get; set; }
        public string? ImageUrl { get; set; }
    }
}
