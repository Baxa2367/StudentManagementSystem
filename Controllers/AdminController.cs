using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Models;
using StudentManagementSystem.Services.Interfaces;
using StudentManagementSystem.ViewModels;

namespace StudentManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IStudentManagementService _studentService;
        private readonly IAdminActivityService _activityService;

        public AdminController(
            UserManager<ApplicationUser> userManager,
            IStudentManagementService studentService,
            IAdminActivityService activityService)
        {
            _userManager = userManager;
            _studentService = studentService;
            _activityService = activityService;
        }

        // GET: /Admin
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var allUsers = _userManager.Users.ToList();

            var students =
                await _userManager.GetUsersInRoleAsync("Student");

            var admins =
                await _userManager.GetUsersInRoleAsync("Admin");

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
            int lockedStudents = 0;

            foreach (var student in students)
            {
                if (await _userManager.IsLockedOutAsync(student))
                {
                    lockedStudents++;
                }
            }

            int activeStudents = students.Count - lockedStudents;

            var model = new AdminDashboardViewModel
            {
                TotalUsers = allUsers.Count,
                TotalStudents = students.Count,
                TotalAdmins = admins.Count,
                RecentStudents = recentStudents,

                ActiveStudents = activeStudents,
                LockedStudents = lockedStudents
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

            var model = activities.Select(x =>
                new AdminActivityViewModel
                {
                    Id = x.Id,
                    AdminEmail = x.AdminEmail,
                    Action = x.Action,
                    TargetUserEmail = x.TargetUserEmail,
                    Description = x.Description,
                    CreatedAt = x.CreatedAt
                }).ToList();

            return View(model);
        }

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

        [HttpGet]
        public async Task<IActionResult> ExportStudentsCsv()
        {
            var students = await _userManager.GetUsersInRoleAsync("Student");

            var csv = new System.Text.StringBuilder();

            // Заголовки таблицы.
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
                    EscapeCsv(student.CreatedAt?.ToString("yyyy-MM-dd HH:mm:ss") ?? ""),
                    EscapeCsv(status)
                );

                csv.AppendLine(line);
            }

            // BOM нужен для корректного отображения кириллицы в Excel.
            var bytes = System.Text.Encoding.UTF8.GetPreamble()
                .Concat(System.Text.Encoding.UTF8.GetBytes(csv.ToString()))
                .ToArray();

            string fileName =
                $"students_{DateTime.Now:yyyy-MM-dd_HH-mm}.csv";

            return File(
                bytes,
                "text/csv; charset=utf-8",
                fileName
            );
        }

        private static string EscapeCsv(string value)
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}