using Microsoft.AspNetCore.Identity;
using StudentManagementSystem.ViewModels;

namespace StudentManagementSystem.Services.Interfaces
{
    public interface IStudentManagementService
    {
        Task<StudentsIndexViewModel> GetStudentsAsync(
            string? searchTerm,
            string sortOrder,
            int page,
            int pageSize);

        Task<StudentDetailsViewModel?> GetDetailsAsync(string id);

        Task<IdentityResult> UpdateAsync(
            string id,
            AdminEditStudentViewModel model);

        Task<IdentityResult> DeleteAsync(string id);

        Task<IdentityResult> SetLockoutAsync(
            string id,
            bool locked);
    }
}