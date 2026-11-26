
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using StudentManagementSystem.Models;
using StudentManagementSystem.Services.Interfaces;
using StudentManagementSystem.ViewModels;
using StudentManagementSystem.Data;

using System.Globalization;
using System.Text;

namespace StudentManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IStudentManagementService _studentService;
        private readonly IAdminActivityService _activityService;
        private readonly ApplicationDbContext _context;

        public AdminController(
            UserManager<ApplicationUser> userManager,
            IStudentManagementService studentService,
            IAdminActivityService activityService,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _studentService = studentService;
            _activityService = activityService;
            _context = context;
        }

        // GET: /Admin
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Все даты для PostgreSQL должны использовать UTC.
            var utcNow = DateTime.UtcNow;

            var usersQuery = _context.Users.AsNoTracking();

            // Получение общего количества пользователей.
            int totalUsers = await usersQuery.CountAsync();

            // Получение пользователей по ролям.
            var students = await _userManager.GetUsersInRoleAsync("Student");
            var admins = await _userManager.GetUsersInRoleAsync("Admin");

            // Подсчёт заблокированных студентов.
            int lockedStudents = 0;

            foreach (var student in students)
            {
                if (await _userManager.IsLockedOutAsync(student))
                {
                    lockedStudents++;
                }
            }

            int activeStudents = students.Count - lockedStudents;

            // Регистрации за последние 7 и 30 дней.
            var sevenDaysAgo = utcNow.AddDays(-7);
            var thirtyDaysAgo = utcNow.AddDays(-30);

            int newUsersLast7Days = await usersQuery.CountAsync(u =>
                u.CreatedAt.HasValue &&
                u.CreatedAt.Value >= sevenDaysAgo &&
                u.CreatedAt.Value <= utcNow);

            int newUsersLast30Days = await usersQuery.CountAsync(u =>
                u.CreatedAt.HasValue &&
                u.CreatedAt.Value >= thirtyDaysAgo &&
                u.CreatedAt.Value <= utcNow);

            // Начало периода: текущий месяц и предыдущие 11 месяцев.
            // Важно: DateTimeKind.Utc обязателен для PostgreSQL
            // при использовании timestamp with time zone.
            var firstMonth = DateTime.SpecifyKind(
                new DateTime(utcNow.Year, utcNow.Month, 1)
                    .AddMonths(-11),
                DateTimeKind.Utc
            );

            // Получение дат регистрации.
            var registrationDates = await usersQuery
                .Where(u =>
                    u.CreatedAt.HasValue &&
                    u.CreatedAt.Value >= firstMonth &&
                    u.CreatedAt.Value <= utcNow)
                .Select(u => u.CreatedAt!.Value)
                .ToListAsync();

            // Формирование данных для графика регистраций.
            var registrationGroups = registrationDates
                .GroupBy(d => new { d.Year, d.Month })
                .ToDictionary(
                    g => $"{g.Key.Year}-{g.Key.Month}",
                    g => g.Count()
                );

            var culture = CultureInfo.GetCultureInfo("ru-RU");

            var registrationMonths = new List<string>();
            var registrationCounts = new List<int>();

            for (int i = 0; i < 12; i++)
            {
                var month = firstMonth.AddMonths(i);
                string key = $"{month.Year}-{month.Month}";

                registrationMonths.Add(
                    month.ToString("MMM", culture)
                );

                registrationCounts.Add(
                    registrationGroups.TryGetValue(key, out int count)
                        ? count
                        : 0
                );
            }

            // Данные для диаграммы распределения пользователей.
            var roleLabels = new List<string>
            {
                "Студенты",
                "Администраторы"
            };

            var roleCounts = new List<int>
            {
                students.Count,
                admins.Count
            };

            // Последние 5 зарегистрированных студентов.
            var recentStudents = students
                .OrderByDescending(s => s.CreatedAt)
                .Take(5)
                .Select(s => new StudentListViewModel
                {
                    Id = s.Id,
                    FirstName = s.FirstName,
                    LastName = s.LastName,
                    Email = s.Email ?? string.Empty,
                    CreatedAt = s.CreatedAt
                })
                .ToList();

            // Последние 6 действий администратора.
            var recentActivities = await _activityService.GetRecentAsync(6);

            var activityViewModels = recentActivities
                .Select(x => new AdminActivityViewModel
                {
                    Id = x.Id,
                    AdminEmail = x.AdminEmail,
                    Action = x.Action,
                    TargetUserEmail = x.TargetUserEmail,
                    Description = x.Description,
                    CreatedAt = x.CreatedAt
                })
                .ToList();

            // Формирование модели административной панели.
            var model = new AdminDashboardViewModel
            {
                TotalUsers = totalUsers,
                TotalStudents = students.Count,
                TotalAdmins = admins.Count,

                ActiveStudents = activeStudents,
                LockedStudents = lockedStudents,

                NewUsersLast7Days = newUsersLast7Days,
                NewUsersLast30Days = newUsersLast30Days,

                RegistrationMonths = registrationMonths,
                RegistrationCounts = registrationCounts,

                RoleLabels = roleLabels,
                RoleCounts = roleCounts,

                RecentStudents = recentStudents,
                RecentActivities = activityViewModels
            };

            return View(model);
        }

        // GET: /Admin/Edit/id
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var student = await _studentService.GetDetailsAsync(id);

            if (student == null)
                return NotFound();

            var model = new AdminEditStudentViewModel
            {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                Email = student.Email,
                PhoneNumber = student.PhoneNumber
            };

            var user = await _userManager.FindByIdAsync(id);

            model.IsLocked = user != null &&
                await _userManager.IsLockedOutAsync(user);

            return View(model);
        }

        // POST: /Admin/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            AdminEditStudentViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _studentService.UpdateAsync(
                model.Id,
                model
            );

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        error.Description
                    );
                }

                return View(model);
            }

            await LogActivityAsync(
                "StudentUpdated",
                model.Id,
                model.Email,
                $"Изменены данные студента: {model.FirstName} {model.LastName}"
            );

            TempData["SuccessMessage"] =
                "Данные студента успешно обновлены.";

            return RedirectToAction(
                nameof(Edit),
                new { id = model.Id }
            );
        }

        // POST: /Admin/Lock
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Lock(string id)
        {
            var student = await _studentService.GetDetailsAsync(id);

            if (student == null)
                return NotFound();

            var result = await _studentService.SetLockoutAsync(
                id,
                true
            );

            if (!result.Succeeded)
            {
                TempData["ErrorMessage"] =
                    "Не удалось заблокировать аккаунт.";

                return RedirectToAction("Index", "Students");
            }

            await LogActivityAsync(
                "StudentLocked",
                id,
                student.Email,
                $"Заблокирован аккаунт студента {student.FullName}"
            );

            TempData["SuccessMessage"] =
                $"Аккаунт {student.FullName} заблокирован.";

            return RedirectToAction("Index", "Students");
        }

        // POST: /Admin/Unlock
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unlock(string id)
        {
            var student = await _studentService.GetDetailsAsync(id);

            if (student == null)
                return NotFound();

            var result = await _studentService.SetLockoutAsync(
                id,
                false
            );

            if (!result.Succeeded)
            {
                TempData["ErrorMessage"] =
                    "Не удалось разблокировать аккаунт.";

                return RedirectToAction("Index", "Students");
            }

            await LogActivityAsync(
                "StudentUnlocked",
                id,
                student.Email,
                $"Разблокирован аккаунт студента {student.FullName}"
            );

            TempData["SuccessMessage"] =
                $"Аккаунт {student.FullName} разблокирован.";

            return RedirectToAction("Index", "Students");
        }

        // POST: /Admin/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var student = await _studentService.GetDetailsAsync(id);

            if (student == null)
                return NotFound();

            var result = await _studentService.DeleteAsync(id);

            if (!result.Succeeded)
            {
                TempData["ErrorMessage"] =
                    string.Join(" ", result.Errors.Select(e => e.Description));

                return RedirectToAction("Index", "Students");
            }

            await LogActivityAsync(
                "StudentDeleted",
                id,
                student.Email,
                $"Удалён студент {student.FullName}"
            );

            TempData["SuccessMessage"] =
                $"Студент {student.FullName} удалён.";

            return RedirectToAction("Index", "Students");
        }

        // GET: /Admin/Activity
        [HttpGet]
        public async Task<IActionResult> Activity()
        {
            var activities = await _activityService.GetRecentAsync(100);

            var model = activities
                .Select(x => new AdminActivityViewModel
                {
                    Id = x.Id,
                    AdminEmail = x.AdminEmail,
                    Action = x.Action,
                    TargetUserEmail = x.TargetUserEmail,
                    Description = x.Description,
                    CreatedAt = x.CreatedAt
                })
                .ToList();

            return View(model);
        }

        // Запись действия администратора.
        private async Task LogActivityAsync(
            string action,
            string targetUserId,
            string targetUserEmail,
            string description)
        {
            var admin = await _userManager.GetUserAsync(User);

            if (admin == null)
                return;

            await _activityService.LogAsync(
                admin.Id,
                admin.Email ?? admin.UserName ?? "Unknown",
                action,
                targetUserId,
                targetUserEmail,
                description
            );
        }

        // GET: /Admin/ExportStudentsCsv
        [HttpGet]
        public async Task<IActionResult> ExportStudentsCsv()
        {
            var students = await _userManager.GetUsersInRoleAsync("Student");

            var csv = new StringBuilder();

            csv.AppendLine(
                "ID;FirstName;LastName;Email;PhoneNumber;CreatedAt;Status"
            );

            foreach (var student in students)
            {
                var isLocked = await _userManager.IsLockedOutAsync(student);

                string status = isLocked ? "Blocked" : "Active";

                string line = string.Join(";",
                    EscapeCsv(student.Id),
                    EscapeCsv(student.FirstName),
                    EscapeCsv(student.LastName),
                    EscapeCsv(student.Email ?? ""),
                    EscapeCsv(student.PhoneNumber ?? ""),
                    EscapeCsv(
                        student.CreatedAt?.ToString(
                            "yyyy-MM-dd HH:mm:ss",
                            CultureInfo.InvariantCulture
                        ) ?? ""
                    ),
                    EscapeCsv(status)
                );

                csv.AppendLine(line);
            }

            // UTF-8 BOM для корректного отображения кириллицы в Excel.
            var encoding = new UTF8Encoding(true);

            var bytes = encoding.GetPreamble()
                .Concat(encoding.GetBytes(csv.ToString()))
                .ToArray();

            string fileName =
                $"students_{DateTime.UtcNow:yyyy-MM-dd_HH-mm}.csv";

            return File(
                bytes,
                "text/csv; charset=utf-8",
                fileName
            );
        }

        // Экранирование значений CSV.
        private static string EscapeCsv(string value)
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}
