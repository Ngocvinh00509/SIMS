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
    public class ScheduleManagerModel : PageModel
    {
        private readonly IClassService _classService;
        private readonly IFacultyService _facultyService; // Cần để Admin chọn GV
        private readonly ICourseService _courseService;   // Cần để Admin chọn Môn khi tạo lịch mới

        public ScheduleManagerModel(
            IClassService classService,
            IFacultyService facultyService,
            ICourseService courseService)
        {
            _classService = classService;
            _facultyService = facultyService;
            _courseService = courseService;
        }

        // Dữ liệu chính (Danh sách Lớp/Lịch)
        public List<ClassDto> Classes { get; set; } = new List<ClassDto>();

        // Dữ liệu phụ (Cho Dropdown của Admin)
        public List<FacultyDto> Faculties { get; set; } = new List<FacultyDto>();
        public List<CourseDto> CoursesList { get; set; } = new List<CourseDto>();

        public async Task<IActionResult> OnGetAsync()
        {
            var role = HttpContext.Session.GetString("Role");
            var userId = HttpContext.Session.GetInt32("UserId");

            if (string.IsNullOrEmpty(role)) return RedirectToPage("/Login");

            // 1. Lấy dữ liệu Lớp học (Nơi chứa lịch)
            var allClasses = await _classService.GetAllAsync();

            if (role == "Admin")
            {
                // --- ADMIN: QUYỀN TỐI CAO ---
                // Thấy hết lịch
                Classes = allClasses.OrderBy(c => c.DayOfWeek).ThenBy(c => c.TimeSlot).ToList();

                // Load dữ liệu cho Modal Tạo/Sửa
                Faculties = (await _facultyService.GetAllAsync()).Where(f => f.IsActive).ToList();
                CoursesList = (await _courseService.GetAllAsync()).ToList();
            }
            else if (role == "Faculty")
            {
                // --- LECTURER: CHỈ XEM CỦA MÌNH ---
                if (userId.HasValue)
                {
                    Classes = allClasses.Where(c => c.FacultyId == userId.Value).ToList();
                }
            }
            else
            {
                return RedirectToPage("/Login");
            }

            return Page();
        }
    }
}