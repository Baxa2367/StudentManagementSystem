
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using StudentManagementSystem.Models.Community;
using StudentManagementSystem.ViewModels.Community;

namespace StudentManagementSystem.Controllers
{
    public class CommunityController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        private static readonly string[] AllowedCategories =
        {
            "Общие вопросы",
            "Учёба",
            "Программирование",
            "Мероприятия",
            "Помощь студентам",
            "Предложения"
        };

        public CommunityController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Главная страница сообщества
        public async Task<IActionResult> Index()
        {
            var now = DateTime.UtcNow;

            var news = await _context.NewsArticles
                .AsNoTracking()
                .Where(x => x.IsPublished)
                .OrderByDescending(x => x.IsPinned)
                .ThenByDescending(x => x.PublishedAt)
                .Take(5)
                .Select(x => new NewsItemViewModel
                {
                    Id = x.Id,
                    Title = x.Title,
                    Summary = x.Summary,
                    Category = x.Category,
                    ImageUrl = x.ImageUrl,
                    Author = x.AuthorEmail ?? "Администрация",
                    PublishedAt = x.PublishedAt ?? x.CreatedAt,
                    IsPinned = x.IsPinned
                })
                .ToListAsync();

            var posts = await _context.ForumPosts
                .AsNoTracking()
                .Where(x => !x.IsDeleted)
                .OrderByDescending(x => x.IsPinned)
                .ThenByDescending(x => x.CreatedAt)
                .Take(8)
                .Select(x => new ForumPostItemViewModel
                {
                    Id = x.Id,
                    Title = x.Title,
                    Content = x.Content,
                    Category = x.Category,
                    Author = x.AuthorEmail ?? "Студент",
                    CreatedAt = x.CreatedAt,
                    CommentsCount = x.Comments.Count(c => !c.IsDeleted),
                    ReactionsCount = x.Reactions.Count,
                    IsPinned = x.IsPinned,
                    IsLocked = x.IsLocked
                })
                .ToListAsync();

            var events = await _context.UniversityEvents
                .AsNoTracking()
                .Where(x => x.IsPublished && x.StartsAt >= now)
                .OrderBy(x => x.StartsAt)
                .Take(5)
                .Select(x => new EventItemViewModel
                {
                    Id = x.Id,
                    Title = x.Title,
                    Description = x.Description,
                    Location = x.Location,
                    StartsAt = x.StartsAt,
                    EndsAt = x.EndsAt,
                    ImageUrl = x.ImageUrl
                })
                .ToListAsync();

            var model = new CommunityIndexViewModel
            {
                News = news,
                ForumPosts = posts,
                Events = events,
                TotalNews = await _context.NewsArticles
                    .CountAsync(x => x.IsPublished),

                TotalDiscussions = await _context.ForumPosts
                    .CountAsync(x => !x.IsDeleted),

                TotalComments = await _context.ForumComments
                    .CountAsync(x => !x.IsDeleted),

                TotalEvents = await _context.UniversityEvents
                    .CountAsync(x => x.IsPublished && x.StartsAt >= now)
            };

            return View(model);
        }

        // Страница создания обсуждения
        [Authorize]
        [HttpGet]
        public IActionResult CreatePost()
        {
            return View(new CreateForumPostViewModel());
        }

        // Сохранение обсуждения
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePost(
            CreateForumPostViewModel model)
        {
            model.Title = model.Title?.Trim() ?? string.Empty;
            model.Content = model.Content?.Trim() ?? string.Empty;

            if (!AllowedCategories.Contains(model.Category))
            {
                ModelState.AddModelError(
                    nameof(model.Category),
                    "Выбрана недопустимая категория.");
            }

            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            var post = new ForumPost
            {
                Title = model.Title,
                Content = model.Content,
                Category = model.Category,
                AuthorId = user.Id,
                AuthorEmail = user.Email,
                CreatedAt = DateTime.UtcNow,
                IsPinned = false,
                IsLocked = false,
                IsDeleted = false,
                ViewsCount = 0
            };

            _context.ForumPosts.Add(post);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Обсуждение успешно опубликовано.";

            return RedirectToAction(nameof(Details),
                new { id = post.Id });
        }

        // Просмотр отдельного обсуждения
        public async Task<IActionResult> Details(int id)
        {
            var post = await _context.ForumPosts
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.Id == id && !x.IsDeleted);

            if (post == null)
                return NotFound();

            // Увеличиваем количество просмотров
            await _context.ForumPosts
                .Where(x => x.Id == id)
                .ExecuteUpdateAsync(update =>
                    update.SetProperty(
                        x => x.ViewsCount,
                        x => x.ViewsCount + 1));

            var comments = await _context.ForumComments
                .AsNoTracking()
                .Where(x =>
                    x.ForumPostId == id &&
                    !x.IsDeleted)
                .OrderBy(x => x.CreatedAt)
                .Select(x => new ForumCommentItemViewModel
                {
                    Id = x.Id,
                    ParentCommentId = x.ParentCommentId,
                    Content = x.Content,
                    Author = x.AuthorEmail ?? "Студент",
                    CreatedAt = x.CreatedAt
                })
                .ToListAsync();

            var userId = _userManager.GetUserId(User);

            var model = new ForumPostDetailsViewModel
            {
                Id = post.Id,
                Title = post.Title,
                Content = post.Content,
                Category = post.Category,
                Author = post.AuthorEmail ?? "Студент",
                CreatedAt = post.CreatedAt,
                IsPinned = post.IsPinned,
                IsLocked = post.IsLocked,
                Comments = comments,
                CommentsCount = comments.Count,

                ReactionsCount = await _context.PostReactions
                    .CountAsync(x => x.ForumPostId == id),

                IsLikedByCurrentUser = userId != null &&
                    await _context.PostReactions.AnyAsync(x =>
                        x.ForumPostId == id &&
                        x.UserId == userId)
            };

            return View(model);
        }

        // Добавление комментария или ответа
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(
            AddForumCommentViewModel model)
        {
            var content = model.Content?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(content) ||
                content.Length < 2 ||
                content.Length > 3000)
            {
                TempData["ErrorMessage"] =
                    "Комментарий должен содержать от 2 до 3000 символов.";

                return RedirectToAction(nameof(Details),
                    new { id = model.ForumPostId });
            }

            var post = await _context.ForumPosts
                .FirstOrDefaultAsync(x =>
                    x.Id == model.ForumPostId &&
                    !x.IsDeleted);

            if (post == null)
                return NotFound();

            if (post.IsLocked)
            {
                TempData["ErrorMessage"] =
                    "Обсуждение закрыто. Комментирование недоступно.";

                return RedirectToAction(nameof(Details),
                    new { id = model.ForumPostId });
            }

            if (model.ParentCommentId.HasValue)
            {
                var parentExists = await _context.ForumComments
                    .AnyAsync(x =>
                        x.Id == model.ParentCommentId.Value &&
                        x.ForumPostId == model.ForumPostId &&
                        !x.IsDeleted);

                if (!parentExists)
                    return BadRequest();
            }

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            var comment = new ForumComment
            {
                ForumPostId = model.ForumPostId,
                ParentCommentId = model.ParentCommentId,
                Content = content,
                AuthorId = user.Id,
                AuthorEmail = user.Email,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            _context.ForumComments.Add(comment);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Комментарий добавлен.";

            return RedirectToAction(nameof(Details),
                new { id = model.ForumPostId });
        }

        // Добавление или удаление реакции
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleReaction(
            int postId)
        {
            var postExists = await _context.ForumPosts
                .AnyAsync(x =>
                    x.Id == postId &&
                    !x.IsDeleted);

            if (!postExists)
                return NotFound();

            var userId = _userManager.GetUserId(User);

            if (userId == null)
                return Challenge();

            var existingReaction = await _context.PostReactions
                .FirstOrDefaultAsync(x =>
                    x.ForumPostId == postId &&
                    x.UserId == userId);

            if (existingReaction != null)
            {
                _context.PostReactions.Remove(existingReaction);
            }
            else
            {
                _context.PostReactions.Add(new PostReaction
                {
                    ForumPostId = postId,
                    UserId = userId,
                    CreatedAt = DateTime.UtcNow
                });
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details),
                new { id = postId });
        }
    }
}
