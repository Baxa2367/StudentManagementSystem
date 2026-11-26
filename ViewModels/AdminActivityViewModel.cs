namespace StudentManagementSystem.ViewModels
{
    public class AdminActivityViewModel
    {
        public int Id { get; set; }

        public string AdminEmail { get; set; } = string.Empty;

        public string Action { get; set; } = string.Empty;

        public string TargetUserEmail { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}