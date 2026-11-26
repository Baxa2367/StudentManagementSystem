namespace StudentManagementSystem.ViewModels
{
    public class StudentsIndexViewModel
    {
        public List<StudentListViewModel> Students { get; set; }
            = new();

        public string? SearchTerm { get; set; }

        public string SortOrder { get; set; } = "name";

        public int CurrentPage { get; set; }

        public int TotalPages { get; set; }

        public int TotalStudents { get; set; }

        public int PageSize { get; set; } = 5;

        public bool HasPreviousPage => CurrentPage > 1;

        public bool HasNextPage => CurrentPage < TotalPages;
    }
}