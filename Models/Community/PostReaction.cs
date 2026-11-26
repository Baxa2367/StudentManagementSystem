namespace StudentManagementSystem.Models.Community
{
    public class PostReaction
    {
        public int Id { get; set; }

        public int ForumPostId { get; set; }

        public ForumPost ForumPost { get; set; } = null!;

        public string UserId { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}