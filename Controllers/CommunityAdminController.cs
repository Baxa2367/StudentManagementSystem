
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using StudentManagementSystem.Models.Community;
using StudentManagementSystem.ViewModels.Community.Admin;

namespace StudentManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("CommunityAdmin")]
    public class CommunityAdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        private static readonly string[] AllowedCategories =
        {
            "Объявления",
            "Новости университета",
            "Образование",
            "Наука",
            "Студенческая жизнь",
            "Достижения",
            "Мероприятия"
        };

        public CommunityAdminController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ==========================================
        // ГЛАВНАЯ ПАНЕЛЬ COMMUNITY ADMIN
        // ==========================================

        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var model = new CommunityAdminDashboardViewModel
            {
                TotalNews = await _context.NewsArticles.CountAsync(),

                PublishedNews = await _context.NewsArticles
                    .CountAsync(x => x.IsPublished),

                DraftNews = await _context.NewsArticles
                    .CountAsync(x => !x.IsPublished),

                TotalEvents = await _context.UniversityEvents.CountAsync(),

                PublishedEvents = await _context.UniversityEvents
                    .CountAsync(x => x.IsPublished),

                TotalDiscussions = await _context.ForumPosts
                    .CountAsync(x => !x.IsDeleted),

                TotalComments = await _context.ForumComments
                    .CountAsync(x => !x.IsDeleted),

                LockedDiscussions = await _context.ForumPosts
                    .CountAsync(x => !x.IsDeleted && x.IsLocked),

                RecentActivities = await _context.AdminActivities
                    .AsNoTracking()
                    .Where(x => x.Action.StartsWith("Community"))
                    .OrderByDescending(x => x.CreatedAt)
                    .Take(8)
                    .Select(x => new RecentCommunityActivityViewModel
                    {
                        AdminEmail = x.AdminEmail,
                        Action = x.Action,
                        Description = x.Description,
                        CreatedAt = x.CreatedAt
                    })
                    .ToListAsync()
            };

            return View(model);
        }

        // ==========================================
        // СПИСОК НОВОСТЕЙ
        // ==========================================

        [HttpGet("News")]
        public async Task<IActionResult> News()
        {
            var articles = await _context.NewsArticles
                .AsNoTracking()
                .OrderByDescending(x => x.IsPinned)
                .ThenByDescending(x => x.CreatedAt)
                .Select(x => new NewsManagementItemViewModel
                {
                    Id = x.Id,
                    Title = x.Title,
                    Category = x.Category,
                    AuthorEmail = x.AuthorEmail ?? "Администрация",
                    IsPublished = x.IsPublished,
                    IsPinned = x.IsPinned,
                    CreatedAt = x.CreatedAt,
                    PublishedAt = x.PublishedAt
                })
                .ToListAsync();

            var model = new NewsManagementViewModel
            {
                Articles = articles,
                TotalCount = articles.Count,
                PublishedCount = articles.Count(x => x.IsPublished),
                DraftCount = articles.Count(x => !x.IsPublished)
            };

            return View(model);
        }

        // ==========================================
        // СОЗДАНИЕ НОВОСТИ
        // ==========================================

        [HttpGet("CreateNews")]
        public IActionResult CreateNews()
        {
            return View(new NewsEditorViewModel());
        }

        [HttpPost("CreateNews")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateNews(
            NewsEditorViewModel model)
        {
            model.Title = model.Title?.Trim() ?? string.Empty;
            model.Summary = model.Summary?.Trim() ?? string.Empty;
            model.Content = model.Content?.Trim() ?? string.Empty;
            model.Category = model.Category?.Trim() ?? string.Empty;
            model.ImageUrl = string.IsNullOrWhiteSpace(model.ImageUrl)
                ? null
                : model.ImageUrl.Trim();

            ValidateCategory(model.Category);

            if (!ModelState.IsValid)
                return View(model);

            var admin = await _userManager.GetUserAsync(User);

            if (admin == null)
                return Challenge();

            var now = DateTime.UtcNow;

            var article = new NewsArticle
            {
                Title = model.Title,
                Summary = model.Summary,
                Content = model.Content,
                Category = model.Category,
                ImageUrl = model.ImageUrl,

                IsPublished = model.IsPublished,
                IsPinned = model.IsPinned,

                CreatedAt = now,
                PublishedAt = model.IsPublished ? now : null,

                AuthorId = admin.Id,
                AuthorEmail = admin.Email
            };

            _context.NewsArticles.Add(article);

            await _context.SaveChangesAsync();

            await LogCommunityAction(
                "Community.News.Created",
                $"Создана новость: {article.Title}");

            TempData["SuccessMessage"] = model.IsPublished
                ? "Новость создана и опубликована."
                : "Новость сохранена как черновик.";

            return RedirectToAction(nameof(News));
        }

        // ==========================================
        // РЕДАКТИРОВАНИЕ НОВОСТИ
        // ==========================================

        [HttpGet("EditNews/{id:int}")]
        public async Task<IActionResult> EditNews(int id)
        {
            var article = await _context.NewsArticles
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (article == null)
                return NotFound();

            var model = new NewsEditorViewModel
            {
                Id = article.Id,
                Title = article.Title,
                Summary = article.Summary,
                Content = article.Content,
                Category = article.Category,
                ImageUrl = article.ImageUrl,
                IsPublished = article.IsPublished,
                IsPinned = article.IsPinned
            };

            return View(model);
        }

        [HttpPost("EditNews/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditNews(
            int id,
            NewsEditorViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            model.Title = model.Title?.Trim() ?? string.Empty;
            model.Summary = model.Summary?.Trim() ?? string.Empty;
            model.Content = model.Content?.Trim() ?? string.Empty;
            model.Category = model.Category?.Trim() ?? string.Empty;
            model.ImageUrl = string.IsNullOrWhiteSpace(model.ImageUrl)
                ? null
                : model.ImageUrl.Trim();

            ValidateCategory(model.Category);

            if (!ModelState.IsValid)
                return View(model);

            var article = await _context.NewsArticles
                .FirstOrDefaultAsync(x => x.Id == id);

            if (article == null)
                return NotFound();

            var wasPublished = article.IsPublished;

            article.Title = model.Title;
            article.Summary = model.Summary;
            article.Content = model.Content;
            article.Category = model.Category;
            article.ImageUrl = model.ImageUrl;

            article.IsPublished = model.IsPublished;
            article.IsPinned = model.IsPinned;

            article.UpdatedAt = DateTime.UtcNow;

            if (!wasPublished && model.IsPublished)
            {
                article.PublishedAt = DateTime.UtcNow;
            }

            if (wasPublished && !model.IsPublished)
            {
                article.PublishedAt = null;
            }

            await _context.SaveChangesAsync();

            await LogCommunityAction(
                "Community.News.Updated",
                $"Обновлена новость: {article.Title}");

            TempData["SuccessMessage"] = "Новость обновлена.";

            return RedirectToAction(nameof(News));
        }

        // ==========================================
        // ПУБЛИКАЦИЯ / СНЯТИЕ С ПУБЛИКАЦИИ
        // ==========================================

        [HttpPost("ToggleNewsPublication/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleNewsPublication(int id)
        {
            var article = await _context.NewsArticles
                .FirstOrDefaultAsync(x => x.Id == id);

            if (article == null)
                return NotFound();

            article.IsPublished = !article.IsPublished;

            article.PublishedAt = article.IsPublished
                ? DateTime.UtcNow
                : null;

            article.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            await LogCommunityAction(
                "Community.News.PublicationChanged",
                article.IsPublished
                    ? $"Опубликована новость: {article.Title}"
                    : $"Снята с публикации новость: {article.Title}");

            TempData["SuccessMessage"] = article.IsPublished
                ? "Новость опубликована."
                : "Новость снята с публикации.";

            return RedirectToAction(nameof(News));
        }

        // ==========================================
        // ЗАКРЕПЛЕНИЕ НОВОСТИ
        // ==========================================

        [HttpPost("ToggleNewsPin/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleNewsPin(int id)
        {
            var article = await _context.NewsArticles
                .FirstOrDefaultAsync(x => x.Id == id);

            if (article == null)
                return NotFound();

            article.IsPinned = !article.IsPinned;
            article.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            await LogCommunityAction(
                "Community.News.PinChanged",
                article.IsPinned
                    ? $"Закреплена новость: {article.Title}"
                    : $"Откреплена новость: {article.Title}");

            TempData["SuccessMessage"] = article.IsPinned
                ? "Новость закреплена."
                : "Закрепление новости снято.";

            return RedirectToAction(nameof(News));
        }

        // ==========================================
        // УДАЛЕНИЕ НОВОСТИ
        // ==========================================

        [HttpPost("DeleteNews/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteNews(int id)
        {
            var article = await _context.NewsArticles
                .FirstOrDefaultAsync(x => x.Id == id);

            if (article == null)
                return NotFound();

            var title = article.Title;

            _context.NewsArticles.Remove(article);

            await _context.SaveChangesAsync();

            await LogCommunityAction(
                "Community.News.Deleted",
                $"Удалена новость: {title}");

            TempData["SuccessMessage"] = "Новость удалена.";

            return RedirectToAction(nameof(News));
        }

        // ==========================================
        // ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ
        // ==========================================

        private void ValidateCategory(string category)
        {
            if (!AllowedCategories.Contains(category))
            {
                ModelState.AddModelError(
                    nameof(NewsEditorViewModel.Category),
                    "Выбрана недопустимая категория.");
            }
        }

        private async Task LogCommunityAction(
            string action,
            string description)
        {
            var admin = await _userManager.GetUserAsync(User);

            if (admin == null)
                return;

            _context.AdminActivities.Add(new AdminActivity
            {
                AdminId = admin.Id,
                AdminEmail = admin.Email ?? string.Empty,
                Action = action,

                // В этой записи действие относится к контенту,
                // а не к конкретному пользователю.
                TargetUserId = string.Empty,
                TargetUserEmail = string.Empty,

                Description = description,
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
        }
    }
}
