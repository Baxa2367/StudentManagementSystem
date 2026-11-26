namespace StudentManagementSystem.Models
{
    public class AdminActivity
    {
        public int Id { get; set; }

        public string AdminId { get; set; } = string.Empty;

        public string AdminEmail { get; set; } = string.Empty;

        public string Action { get; set; } = string.Empty;

        public string TargetUserId { get; set; } = string.Empty;

        public string TargetUserEmail { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}