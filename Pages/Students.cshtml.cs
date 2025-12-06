using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Services.DTOs;
using SIMS.Services.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.Text;

namespace SIMS.Api.Pages
{
    public class StudentsModel : PageModel
    {
        private readonly IStudentService _studentService;
        private readonly ICsvImportService _importService;
        private readonly ICourseService _courseService;

        public StudentsModel(
            IStudentService studentService,
            ICsvImportService importService,
            ICourseService courseService)
        {
            _studentService = studentService;
            _importService = importService;
            _courseService = courseService;
        }

        public List<StudentDto> Students { get; set; } = new List<StudentDto>();
        public List<string> Majors { get; set; } = new List<string>();

        [BindProperty(SupportsGet = true)]
        public string SearchTerm { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var role = HttpContext.Session.GetString("Role");
            var myDept = HttpContext.Session.GetString("MyDepartment"); // Lấy khoa của Admin

            // Cho phép cả Admin và FacultyAdmin
            if (role != "Admin" && role != "FacultyAdmin") return RedirectToPage("/Login");

            var allStudents = await _studentService.GetAllAsync();

            // --- LOGIC PHÂN QUYỀN ---
            if (role == "FacultyAdmin" && !string.IsNullOrEmpty(myDept))
            {
                // Chỉ lấy sinh viên thuộc Khoa của mình
                allStudents = allStudents.Where(s => s.Department == myDept);
            }
            // ------------------------

            // Lấy danh sách ngành để fill dropdown
            var courses = await _courseService.GetAllAsync();
            Majors = courses.Select(c => c.Category).Where(c => !string.IsNullOrEmpty(c)).Distinct().OrderBy(m => m).ToList();
            if (Majors.Count == 0) Majors = new List<string> { "Information Technology", "Business", "Graphic Design", "General" };

            // Tìm kiếm
            if (!string.IsNullOrEmpty(SearchTerm))
            {
                string term = SearchTerm.ToLower();
                Students = allStudents.Where(s =>
                    (s.StudentNumber?.ToLower().Contains(term) ?? false) ||
                    (s.FullName?.ToLower().Contains(term) ?? false) ||
                    (s.Email?.ToLower().Contains(term) ?? false) ||
                    (s.Department?.ToLower().Contains(term) ?? false)
                ).ToList();
            }
            else
            {
                Students = allStudents.ToList();
            }

            return Page();
        }

        // --- EXPORT CSV (Giữ nguyên logic nhưng lọc theo quyền) ---
        public async Task<IActionResult> OnGetExportAsync()
        {
            var role = HttpContext.Session.GetString("Role");
            var myDept = HttpContext.Session.GetString("MyDepartment");

            var students = await _studentService.GetAllAsync();

            // Lọc khi export nếu là FacultyAdmin
            if (role == "FacultyAdmin" && !string.IsNullOrEmpty(myDept))
            {
                students = students.Where(s => s.Department == myDept);
            }

            var builder = new StringBuilder();
            builder.AppendLine("Id,StudentNumber,FullName,Email,Department,PhoneNumber,Address,Gender,DateOfBirth,GPA,Status");

            foreach (var s in students)
            {
                var dob = s.DateOfBirth.HasValue ? s.DateOfBirth.Value.ToString("yyyy-MM-dd") : "";
                var address = s.Address?.Replace(",", ";") ?? "";
                var name = s.FullName?.Replace(",", " ") ?? "";
                builder.AppendLine($"{s.Id},{s.StudentNumber},{name},{s.Email},{s.Department},{s.PhoneNumber},{address},{s.Gender},{dob},{s.GPA},{s.IsActive}");
            }

            return File(Encoding.UTF8.GetBytes(builder.ToString()), "text/csv", "students_export.csv");
        }

        // --- IMPORT CSV ---
        public async Task<IActionResult> OnPostImportAsync(IFormFile csvFile)
        {
            // FacultyAdmin cũng có thể được quyền Import (tùy bạn, ở đây tôi cho phép)
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin" && role != "FacultyAdmin") return RedirectToPage("/Login");

            if (csvFile != null && csvFile.Length > 0)
            {
                try
                {
                    // Lưu ý: ImportService hiện tại import tất cả, chưa có logic validate khoa khi import.
                    // Để đơn giản, ta chấp nhận FacultyAdmin import, nhưng nếu import sv khoa khác thì họ sẽ không thấy (do logic lọc ở trên).
                    var count = await _importService.ImportStudentsFromCsvAsync(csvFile);
                    TempData["SuccessMsg"] = $"Successfully imported {count} students!";
                }
                catch (System.Exception ex)
                {
                    TempData["ErrorMsg"] = "Import Error: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMsg"] = "Please select a valid CSV file.";
            }
            return RedirectToPage();
        }
    }
}