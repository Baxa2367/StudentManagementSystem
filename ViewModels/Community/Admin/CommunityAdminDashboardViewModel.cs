namespace StudentManagementSystem.ViewModels.Community.Admin
{
    public class CommunityAdminDashboardViewModel
    {
        public int TotalNews { get; set; }
        public int PublishedNews { get; set; }
        public int DraftNews { get; set; }

        public int TotalEvents { get; set; }
        public int PublishedEvents { get; set; }

        public int TotalDiscussions { get; set; }
        public int TotalComments { get; set; }

        public int LockedDiscussions { get; set; }

        public List<RecentCommunityActivityViewModel> RecentActivities { get; set; }
            = new();
    }

    public class RecentCommunityActivityViewModel
    {
        public string AdminEmail { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}