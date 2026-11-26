using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models.Community
{
    public class ForumComment
    {
        public int Id { get; set; }

        public int ForumPostId { get; set; }

        public ForumPost ForumPost { get; set; } = null!;

        public int? ParentCommentId { get; set; }

        public ForumComment? ParentComment { get; set; }

        public ICollection<ForumComment> Replies { get; set; }
            = new List<ForumComment>();

        [Required]
        [MaxLength(3000)]
        public string Content { get; set; } = string.Empty;

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public string? AuthorId { get; set; }

        [MaxLength(256)]
        public string? AuthorEmail { get; set; }
    }
}