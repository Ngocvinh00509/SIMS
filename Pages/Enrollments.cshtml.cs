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
    public class EnrollmentsModel : PageModel
    {
        // Khai báo biến (Field) chuẩn có dấu gạch dưới
        private readonly IEnrollmentService _enrollmentService;
        private readonly IStudentService _studentService;
        private readonly IClassService _classService;

        // Constructor (Hàm khởi tạo)
        public EnrollmentsModel(
            IEnrollmentService enrollmentService,
            IStudentService studentService,
            IClassService classService)
        {
            _enrollmentService = enrollmentService;
            _studentService = studentService;
            _classService = classService;
        }

        public List<EnrollmentDto> Enrollments { get; set; } = new List<EnrollmentDto>();
        public List<StudentDto> Students { get; set; } = new List<StudentDto>();
        public List<ClassDto> Classes { get; set; } = new List<ClassDto>();

        public async Task<IActionResult> OnGetAsync()
        {
            // 1. Check Admin rights
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin") return RedirectToPage("/Login");

            // 2. Get the Enrollment list (Use the _enrollmentService variable declared above)
            Enrollments = (await _enrollmentService.GetAllAsync()).ToList();

            // 3. Get the list of Students (for Dropdown)
            Students = (await _studentService.GetAllAsync()).ToList();

            // 4. Get the list of Classes (for Dropdown) - Only get the Active class
            Classes = (await _classService.GetAllAsync())
                        .Where(c => c.IsActive)
                        .ToList();

            return Page();
        }

        // Handler creates new Registration
        public async Task<IActionResult> OnPostCreateAsync(int studentId, int classId)
        {
            // Find a class
            var cls = await _classService.GetByIdAsync(classId);
            if (cls == null)
            {
                return new JsonResult(new { success = false, message = "Class not found." });
            }

            try
            {
                // Call Service to register
                await _enrollmentService.EnrollStudentAsync(studentId, cls.CourseId, classId);
                return new JsonResult(new { success = true });
            }
            catch (System.Exception ex)
            {
                return new JsonResult(new { success = false, message = ex.Message });
            }
        }
    }
}