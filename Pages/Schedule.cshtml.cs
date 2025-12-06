using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Services.DTOs;
using SIMS.Services.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SIMS.Api.Pages
{
    public class ScheduleModel : PageModel
    {
        private readonly IEnrollmentService _enrollmentService;

        public ScheduleModel(IEnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }

        // Danh sách lớp học của sinh viên này
        public List<EnrollmentDto> MyClasses { get; set; } = new List<EnrollmentDto>();

        public async Task<IActionResult> OnGetAsync()
        {
            // 1. Kiểm tra đăng nhập
            var username = HttpContext.Session.GetString("Username");
            var role = HttpContext.Session.GetString("Role");

            if (string.IsNullOrEmpty(username) || role != "Student")
            {
                return RedirectToPage("/Login");
            }

            // 2. Lấy toàn bộ dữ liệu Enrollment từ CSV
            var allEnrollments = await _enrollmentService.GetAllAsync();

            // 3. Lọc ra các lớp của sinh viên đang đăng nhập
            MyClasses = allEnrollments
                .Where(e => e.StudentNumber.ToLower() == username.ToLower())
                .ToList();

            return Page();
        }
    }
}