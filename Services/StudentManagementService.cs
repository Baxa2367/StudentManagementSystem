using Microsoft.AspNetCore.Identity;
using StudentManagementSystem.Models;
using StudentManagementSystem.Services.Interfaces;
using StudentManagementSystem.ViewModels;

namespace StudentManagementSystem.Services
{
    public class StudentManagementService : IStudentManagementService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public StudentManagementService(
            UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<StudentsIndexViewModel> GetStudentsAsync(
            string? searchTerm,
            string sortOrder,
            int page,
            int pageSize)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 50);

            var students =
                await _userManager.GetUsersInRoleAsync("Student");

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var search = searchTerm.Trim();

                students = students.Where(s =>
                    s.FirstName.Contains(
                        search,
                        StringComparison.OrdinalIgnoreCase) ||
                    s.LastName.Contains(
                        search,
                        StringComparison.OrdinalIgnoreCase) ||
                    (s.Email ?? "").Contains(
                        search,
                        StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }

            students = sortOrder switch
            {
                "name_desc" => students
                    .OrderByDescending(s => s.LastName)
                    .ThenByDescending(s => s.FirstName)
                    .ToList(),

                "date" => students
                    .OrderByDescending(s => s.CreatedAt)
                    .ToList(),

                "date_asc" => students
                    .OrderBy(s => s.CreatedAt)
                    .ToList(),

                _ => students
                    .OrderBy(s => s.LastName)
                    .ThenBy(s => s.FirstName)
                    .ToList()
            };

            var total = students.Count;
            var totalPages = (int)Math.Ceiling(total / (double)pageSize);

            if (totalPages > 0)
                page = Math.Min(page, totalPages);

            var pageUsers = students
    .Skip((page - 1) * pageSize)
    .Take(pageSize)
    .ToList();

            var result = new List<StudentListViewModel>();

            foreach (var student in pageUsers)
            {
                result.Add(new StudentListViewModel
                {
                    Id = student.Id,
                    FirstName = student.FirstName,
                    LastName = student.LastName,
                    Email = student.Email ?? string.Empty,
                    CreatedAt = student.CreatedAt,
                    IsLocked = await _userManager.IsLockedOutAsync(student)
                });
            }

            return new StudentsIndexViewModel
            {
                Students = result,
                SearchTerm = searchTerm,
                SortOrder = sortOrder,
                CurrentPage = page,
                TotalPages = totalPages,
                TotalStudents = total,
                PageSize = pageSize
            };
        }

        public async Task<StudentDetailsViewModel?> GetDetailsAsync(string id)
        {
            var student = await _userManager.FindByIdAsync(id);

            if (student == null ||
                !await _userManager.IsInRoleAsync(student, "Student"))
            {
                return null;
            }

            return new StudentDetailsViewModel
            {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                Email = student.Email ?? string.Empty,
                PhoneNumber = student.PhoneNumber,
                CreatedAt = student.CreatedAt
            };
        }

        public async Task<IdentityResult> UpdateAsync(
            string id,
            AdminEditStudentViewModel model)
        {
            var student = await _userManager.FindByIdAsync(id);

            if (student == null ||
                !await _userManager.IsInRoleAsync(student, "Student"))
            {
                return IdentityResult.Failed(
                    new IdentityError
                    {
                        Description = "Студент не найден."
                    });
            }

            var email = model.Email.Trim();

            var existingUser =
                await _userManager.FindByEmailAsync(email);

            if (existingUser != null && existingUser.Id != student.Id)
            {
                return IdentityResult.Failed(
                    new IdentityError
                    {
                        Description = "Этот Email уже используется."
                    });
            }

            student.FirstName = model.FirstName.Trim();
            student.LastName = model.LastName.Trim();
            student.Email = email;
            student.UserName = email;
            student.PhoneNumber = string.IsNullOrWhiteSpace(model.PhoneNumber)
                ? null
                : model.PhoneNumber.Trim();

            return await _userManager.UpdateAsync(student);
        }

        public async Task<IdentityResult> DeleteAsync(string id)
        {
            var student = await _userManager.FindByIdAsync(id);

            if (student == null ||
                !await _userManager.IsInRoleAsync(student, "Student"))
            {
                return IdentityResult.Failed(
                    new IdentityError
                    {
                        Description = "Студент не найден."
                    });
            }

            return await _userManager.DeleteAsync(student);
        }

        public async Task<IdentityResult> SetLockoutAsync(
            string id,
            bool locked)
        {
            var student = await _userManager.FindByIdAsync(id);

            if (student == null ||
                !await _userManager.IsInRoleAsync(student, "Student"))
            {
                return IdentityResult.Failed(
                    new IdentityError
                    {
                        Description = "Студент не найден."
                    });
            }

            if (!await _userManager.GetLockoutEnabledAsync(student))
            {
                var enableResult =
                    await _userManager.SetLockoutEnabledAsync(student, true);

                if (!enableResult.Succeeded)
                    return enableResult;
            }

            var lockoutEnd = locked
                ? DateTimeOffset.MaxValue
                : (DateTimeOffset?)null;

            return await _userManager.SetLockoutEndDateAsync(
                student,
                lockoutEnd);
        }
    }
}