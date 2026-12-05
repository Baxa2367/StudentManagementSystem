
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using StudentManagementSystem.Services.Interfaces;
using StudentManagementSystem.ViewModels;

namespace StudentManagementSystem.Services
{
    public class StudentManagementService : IStudentManagementService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public StudentManagementService(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<StudentsIndexViewModel> GetStudentsAsync(
            string? searchTerm,
            string sortOrder,
            int page,
            int pageSize)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 50);

            searchTerm = searchTerm?.Trim();

            // Получаем только пользователей с ролью Student.
            // Запрос выполняется непосредственно в PostgreSQL.
            var query = _context.Users
                .AsNoTracking()
                .Where(user =>
                    _context.UserRoles.Any(userRole =>
                        userRole.UserId == user.Id &&
                        _context.Roles.Any(role =>
                            role.Id == userRole.RoleId &&
                            role.Name == "Student")));

            // Серверный поиск по имени, фамилии и специальности.
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var search = searchTerm;

                query = query.Where(s =>
                    EF.Functions.ILike(s.FirstName, $"%{search}%") ||
                    EF.Functions.ILike(s.LastName, $"%{search}%") ||
                    (s.Specialty != null &&
                     EF.Functions.ILike(s.Specialty, $"%{search}%"))
                );
            }

            // Сортировка с устойчивым дополнительным ключом.
            query = sortOrder switch
            {
                "name_desc" => query
                    .OrderByDescending(s => s.LastName)
                    .ThenByDescending(s => s.FirstName)
                    .ThenBy(s => s.Id),

                "date" => query
                    .OrderByDescending(s => s.CreatedAt)
                    .ThenBy(s => s.Id),

                "date_asc" => query
                    .OrderBy(s => s.CreatedAt)
                    .ThenBy(s => s.Id),

                _ => query
                    .OrderBy(s => s.LastName)
                    .ThenBy(s => s.FirstName)
                    .ThenBy(s => s.Id)
            };

            // Считаем общее количество до пагинации.
            var total = await query.CountAsync();

            var totalPages = (int)Math.Ceiling(
                total / (double)pageSize);

            if (totalPages > 0)
            {
                page = Math.Min(page, totalPages);
            }
            else
            {
                page = 1;
            }

            // Получаем только записи текущей страницы.
            var pageUsers = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var result = new List<StudentListViewModel>();

            foreach (var student in pageUsers)
            {
                result.Add(new StudentListViewModel
                {
                    Id = student.Id,
                    FirstName = student.FirstName,
                    LastName = student.LastName,
                    Email = student.Email ?? string.Empty,
                    Specialty = student.Specialty,
                    ProfileImagePath = student.ProfileImagePath,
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

        public async Task<StudentDetailsViewModel?> GetDetailsAsync(
            string id)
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

            if (existingUser != null &&
                existingUser.Id != student.Id)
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

            student.PhoneNumber =
    string.IsNullOrWhiteSpace(model.PhoneNumber)
        ? null
        : model.PhoneNumber.Trim();

            student.Specialty = string.IsNullOrWhiteSpace(model.Specialty)
                ? null
                : model.Specialty.Trim();

            student.ProfileImagePath = model.ProfileImagePath;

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
