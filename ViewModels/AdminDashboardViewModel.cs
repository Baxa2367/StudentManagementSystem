
namespace StudentManagementSystem.ViewModels
{
    public class AdminDashboardViewModel
    {
        // Общая статистика
        public int TotalUsers { get; set; }

        public int TotalStudents { get; set; }

        public int TotalAdmins { get; set; }

        public int ActiveStudents { get; set; }

        public int LockedStudents { get; set; }

        // Регистрации за определённый период
        public int NewUsersLast7Days { get; set; }

        public int NewUsersLast30Days { get; set; }

        // Данные для графика регистраций
        public List<string> RegistrationMonths { get; set; } = new();

        public List<int> RegistrationCounts { get; set; } = new();

        // Распределение пользователей по ролям
        public List<string> RoleLabels { get; set; } = new();

        public List<int> RoleCounts { get; set; } = new();

        // Последние зарегистрированные студенты
        public List<StudentListViewModel> RecentStudents { get; set; }
            = new();

        // Последние действия администратора
        public List<AdminActivityViewModel> RecentActivities { get; set; }
            = new();
    }
}
