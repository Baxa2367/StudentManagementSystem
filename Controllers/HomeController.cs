
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using StudentManagementSystem.ViewModels;
using System.Diagnostics;

namespace StudentManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(
            ILogger<HomeController> logger,
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _logger = logger;
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var model = new HomeDashboardViewModel
            {
                IsAuthenticated = User.Identity?.IsAuthenticated == true,
                IsAdmin = User.Identity?.IsAuthenticated == true
                          && User.IsInRole("Admin")
            };

            // Считаем количество зарегистрированных студентов.
            var students = await _userManager.GetUsersInRoleAsync("Student");
            model.TotalStudents = students.Count;

            // Дополнительная статистика доступна только администратору.
            if (model.IsAdmin)
            {
                model.TotalUsers = await _context.Users.CountAsync();

                var admins = await _userManager.GetUsersInRoleAsync("Admin");
                model.TotalAdmins = admins.Count;

                model.LockedUsers = await _context.Users
                    .CountAsync(user =>
                        user.LockoutEnd != null &&
                        user.LockoutEnd > DateTimeOffset.UtcNow);

                model.RecentActivities = await _context.AdminActivities
                    .AsNoTracking()
                    .OrderByDescending(activity => activity.CreatedAt)
                    .Take(6)
                    .ToListAsync();
            }

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}