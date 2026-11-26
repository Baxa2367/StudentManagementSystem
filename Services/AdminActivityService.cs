using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using StudentManagementSystem.Services.Interfaces;

namespace StudentManagementSystem.Services
{
    public class AdminActivityService : IAdminActivityService
    {
        private readonly ApplicationDbContext _context;

        public AdminActivityService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task LogAsync(
            string adminId,
            string adminEmail,
            string action,
            string targetUserId,
            string targetUserEmail,
            string description)
        {
            var activity = new AdminActivity
            {
                AdminId = adminId,
                AdminEmail = adminEmail,
                Action = action,
                TargetUserId = targetUserId,
                TargetUserEmail = targetUserEmail,
                Description = description,
                CreatedAt = DateTime.UtcNow
            };

            _context.AdminActivities.Add(activity);

            await _context.SaveChangesAsync();
        }

        public async Task<List<AdminActivity>> GetRecentAsync(int count = 50)
        {
            count = Math.Clamp(count, 1, 200);

            return await _context.AdminActivities
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedAt)
                .Take(count)
                .ToListAsync();
        }
    }
}