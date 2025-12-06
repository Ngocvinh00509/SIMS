using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Services.DTOs;
using SIMS.Services.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace SIMS.Api.Pages
{
    public class CoursesModel : PageModel
    {
        private readonly ICourseService _courseService;
        private readonly IEnrollmentService _enrollmentService;
        private readonly IStudentService _studentService;
        private readonly ICsvImportService _importService;

        public CoursesModel(
            ICourseService courseService,
            IEnrollmentService enrollmentService,
            IStudentService studentService,
            ICsvImportService importService)
        {
            _courseService = courseService;
            _enrollmentService = enrollmentService;
            _studentService = studentService;
            _importService = importService;
        }

        public List<CourseDto> Courses { get; set; } = new List<CourseDto>();

        // --- BIẾN MỚI ---
        public string CurrentAdminDept { get; set; } = "";
        // ----------------

        [BindProperty(SupportsGet = true)]
        public string SearchTerm { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var role = HttpContext.Session.GetString("Role");
            var myDept = HttpContext.Session.GetString("MyDepartment");

            if (string.IsNullOrEmpty(role)) return RedirectToPage("/Login");

            // Gán biến View
            if (role == "FacultyAdmin") CurrentAdminDept = myDept;

            var allCourses = await _courseService.GetAllAsync();

            // --- LOGIC PHÂN QUYỀN ---
            if (role == "FacultyAdmin" && !string.IsNullOrEmpty(myDept))
            {
                // Chỉ lấy môn học thuộc Khoa (Category) của mình
                allCourses = allCourses.Where(c => c.Category == myDept);
            }
            // ------------------------

            if (!string.IsNullOrEmpty(SearchTerm))
            {
                string term = SearchTerm.ToLower();
                Courses = allCourses.Where(c =>
                    c.CourseName.ToLower().Contains(term) ||
                    c.CourseCode.ToLower().Contains(term) ||
                    c.Category.ToLower().Contains(term)
                ).ToList();
            }
            else
            {
                Courses = allCourses.ToList();
            }

            return Page();
        }
        // ... (Các hàm Post giữ nguyên)
        public async Task<IActionResult> OnPostImportAsync(IFormFile csvFile)
        {
            // Cho phép FacultyAdmin import
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin" && role != "FacultyAdmin") return RedirectToPage();

            if (csvFile != null && csvFile.Length > 0)
            {
                try
                {
                    var count = await _importService.ImportCoursesFromCsvAsync(csvFile);
                    TempData["SuccessMsg"] = $"Successfully imported {count} courses!";
                }
                catch (System.Exception ex)
                {
                    TempData["ErrorMsg"] = "Import failed: " + ex.Message;
                }
            }
            else { TempData["ErrorMsg"] = "Please select a valid CSV file."; }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEnrollAsync(int courseId)
        {
            var username = HttpContext.Session.GetString("Username");
            var role = HttpContext.Session.GetString("Role");
            if (role != "Student") return RedirectToPage();

            // ... (Giữ nguyên logic Enroll cũ của Student)
            var student = await _studentService.GetByStudentNumberAsync(username);
            if (student != null)
            {
                try { await _enrollmentService.EnrollStudentAsync(student.Id, courseId); TempData["SuccessMsg"] = "Successfully enrolled!"; }
                catch { TempData["ErrorMsg"] = "Already enrolled."; }
            }
            return RedirectToPage();
        }
    }
}