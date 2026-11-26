
using StudentManagementSystem.Models;

namespace StudentManagementSystem.ViewModels
{
    public class HomeDashboardViewModel
    {
        public bool IsAuthenticated { get; set; }
        public bool IsAdmin { get; set; }

        // Общая статистика
        public int TotalStudents { get; set; }

        // Расширенная статистика администратора
        public int TotalUsers { get; set; }
        public int TotalAdmins { get; set; }
        public int LockedUsers { get; set; }

        // Последние действия администратора
        public List<AdminActivity> RecentActivities { get; set; } = new();
    }
}