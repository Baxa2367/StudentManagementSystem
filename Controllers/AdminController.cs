
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;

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
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<AdminController> _logger;

        public AdminController(
            UserManager<ApplicationUser> userManager,
            IStudentManagementService studentService,
            IAdminActivityService activityService,
            IWebHostEnvironment environment,
            ApplicationDbContext context,
            ILogger<AdminController> logger)
        {
            _userManager = userManager;
            _environment = environment;
            _studentService = studentService;
            _activityService = activityService;
            _context = context;
            _logger = logger;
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

            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            var model = new AdminEditStudentViewModel
            {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                Email = student.Email,
                PhoneNumber = student.PhoneNumber,
                Specialty = user.Specialty
            };

            model.ProfileImagePath = user.ProfileImagePath;
            model.IsLocked = await _userManager.IsLockedOutAsync(user);

            return View(model);
        }

        // POST: /Admin/Edit

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AdminEditStudentViewModel model)
        {
            var student = await _userManager.FindByIdAsync(model.Id);

            if (student == null ||
                !await _userManager.IsInRoleAsync(student, "Student"))
            {
                _logger.LogWarning("Attempted to edit a missing or non-student account {StudentId}", model.Id);
                return NotFound();
            }

            // Сохраняем старый путь, если новое изображение не выбрано.
            var oldImagePath = student.ProfileImagePath;
            model.ProfileImagePath = oldImagePath;
            model.IsLocked = await _userManager.IsLockedOutAsync(student);

            if (!ModelState.IsValid)
            {
                _logger.LogInformation("Student edit validation failed for {StudentId}", model.Id);
                return View(model);
            }

            string? newImagePath = null;

            if (model.ProfileImage != null && model.ProfileImage.Length > 0)
            {
                try
                {
                    newImagePath = await SaveProfileImageAsync(model.ProfileImage);
                    model.ProfileImagePath = newImagePath;
                }
                catch (InvalidDataException ex)
                {
                    _logger.LogWarning(ex, "Profile image validation failed for student {StudentId}", model.Id);
                    ModelState.AddModelError(
                        nameof(model.ProfileImage),
                        ex.Message);

                    return View(model);
                }
            }

            var result = await _studentService.UpdateAsync(model.Id, model);

            if (!result.Succeeded)
            {
                _logger.LogWarning("Student update failed for {StudentId}: {Errors}", model.Id,
                    string.Join("; ", result.Errors.Select(error => error.Description)));
                // Если обновление не удалось, удаляем только что загруженный файл.
                if (newImagePath != null)
                    DeleteProfileImage(newImagePath);

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        error.Description);
                }

                return View(model);
            }

            // Старую фотографию удаляем только после успешного обновления.
            if (newImagePath != null && !string.IsNullOrWhiteSpace(oldImagePath))
            {
                DeleteProfileImage(oldImagePath);
            }

            await LogActivityAsync(
                "StudentUpdated",
                model.Id,
                model.Email,
                $"Изменены данные студента: {model.FirstName} {model.LastName}");

            _logger.LogInformation("Student {StudentId} was updated by an administrator", model.Id);

            TempData["SuccessMessage"] =
                "Данные студента успешно обновлены.";

            return RedirectToAction(nameof(Edit), new { id = model.Id });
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


        private async Task<string> SaveProfileImageAsync(IFormFile file)
        {
            const long maxFileSize = 2 * 1024 * 1024;

            if (file.Length > maxFileSize)
                throw new InvalidDataException("Размер изображения не должен превышать 2 МБ.");

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (extension != ".jpg" &&
                extension != ".jpeg" &&
                extension != ".png")
            {
                throw new InvalidDataException("Разрешены только JPG, JPEG и PNG.");
            }

            // Проверяем сигнатуру файла, а не только его расширение.
            await using var input = file.OpenReadStream();
            var header = new byte[8];
            var bytesRead = await input.ReadAsync(header, 0, header.Length);

            bool isJpeg = bytesRead >= 3 &&
                          header[0] == 0xFF &&
                          header[1] == 0xD8 &&
                          header[2] == 0xFF;

            bool isPng = bytesRead == 8 &&
                         header[0] == 0x89 &&
                         header[1] == 0x50 &&
                         header[2] == 0x4E &&
                         header[3] == 0x47 &&
                         header[4] == 0x0D &&
                         header[5] == 0x0A &&
                         header[6] == 0x1A &&
                         header[7] == 0x0A;

            if ((extension == ".png" && !isPng) ||
                ((extension == ".jpg" || extension == ".jpeg") && !isJpeg))
            {
                throw new InvalidDataException("Содержимое файла не соответствует формату изображения.");
            }

            var uploadsFolder = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "profiles");

            Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid():N}{extension}";
            var fullPath = Path.Combine(uploadsFolder, fileName);

            // Возвращаем поток в начало после чтения сигнатуры.
            input.Position = 0;

            await using (var output = new FileStream(fullPath, FileMode.CreateNew))
            {
                await input.CopyToAsync(output);
            }

            _logger.LogInformation("Profile image saved for upload as {FileName}", fileName);

            return $"/uploads/profiles/{fileName}";
        }

        private void DeleteProfileImage(string relativePath)
        {
            const string prefix = "/uploads/profiles/";

            if (!relativePath.StartsWith(prefix, StringComparison.Ordinal))
                return;

            var fileName = Path.GetFileName(relativePath);

            if (string.IsNullOrWhiteSpace(fileName))
                return;

            var fullPath = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "profiles",
                fileName);

            if (System.IO.File.Exists(fullPath))
                System.IO.File.Delete(fullPath);
        }
    }
}
