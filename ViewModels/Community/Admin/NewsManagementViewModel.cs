namespace StudentManagementSystem.ViewModels.Community.Admin
{
    public class NewsManagementViewModel
    {
        public List<NewsManagementItemViewModel> Articles { get; set; }
            = new();

        public int TotalCount { get; set; }
        public int PublishedCount { get; set; }
        public int DraftCount { get; set; }
    }

    public class NewsManagementItemViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string AuthorEmail { get; set; } = string.Empty;

        public bool IsPublished { get; set; }
        public bool IsPinned { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? PublishedAt { get; set; }
    }
}