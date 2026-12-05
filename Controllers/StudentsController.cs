
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Services.Interfaces;

namespace StudentManagementSystem.Controllers
{
    [Authorize]
    public class StudentsController : Controller
    {
        private readonly IStudentManagementService _studentService;

        public StudentsController(
            IStudentManagementService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            string? searchTerm,
            string sortOrder = "name",
            int page = 1)
        {
            searchTerm = searchTerm?.Trim();

            var model = await _studentService.GetStudentsAsync(
                searchTerm,
                sortOrder,
                page,
                5
            );

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return NotFound();

            var model = await _studentService.GetDetailsAsync(id);

            if (model == null)
                return NotFound();

            return View(model);
        }
    }
}