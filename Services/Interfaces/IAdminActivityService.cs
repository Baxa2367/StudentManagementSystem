using StudentManagementSystem.Models;

namespace StudentManagementSystem.Services.Interfaces
{
    public interface IAdminActivityService
    {
        Task LogAsync(
            string adminId,
            string adminEmail,
            string action,
            string targetUserId,
            string targetUserEmail,
            string description);

        Task<List<AdminActivity>> GetRecentAsync(int count = 50);
    }
}