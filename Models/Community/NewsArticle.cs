using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models.Community
{
    public class NewsArticle
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string Summary { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? ImageUrl { get; set; }

        [Required]
        [MaxLength(80)]
        public string Category { get; set; } = "Объявления";

        public bool IsPublished { get; set; }

        public bool IsPinned { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? PublishedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? AuthorId { get; set; }

        [MaxLength(256)]
        public string? AuthorEmail { get; set; }
    }
}