namespace StudentManagementSystem.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }

        public int TotalStudents { get; set; }

        public int TotalAdmins { get; set; }

        public int ActiveStudents { get; set; }

        public int LockedStudents { get; set; }

        public List<StudentListViewModel> RecentStudents { get; set; }
            = new();
    }
}