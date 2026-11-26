using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models.Community
{
    public class ForumPost
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(10000)]
        public string Content { get; set; } = string.Empty;

        [Required]
        [MaxLength(80)]
        public string Category { get; set; } = "Общие вопросы";

        public bool IsPinned { get; set; }

        public bool IsLocked { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public string? AuthorId { get; set; }

        [MaxLength(256)]
        public string? AuthorEmail { get; set; }

        public int ViewsCount { get; set; }

        public ICollection<ForumComment> Comments { get; set; }
            = new List<ForumComment>();

        public ICollection<PostReaction> Reactions { get; set; }
            = new List<PostReaction>();
    }
}