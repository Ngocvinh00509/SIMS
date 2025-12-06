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
    public class MyGradesModel : PageModel
    {
        private readonly IEnrollmentService _enrollService;
        private readonly IStudentService _studentService;

        public MyGradesModel(IEnrollmentService e, IStudentService s)
        {
            _enrollService = e; _studentService = s;
        }

        public List<EnrollmentDto> Transcript { get; set; } = new List<EnrollmentDto>();
        public double CurrentGPA { get; set; } = 0;

        public async Task<IActionResult> OnGetAsync()
        {
            var role = HttpContext.Session.GetString("Role");
            var username = HttpContext.Session.GetString("Username");

            // Chỉ cho phép Student vào
            if (role != "Student" || string.IsNullOrEmpty(username))
            {
                return RedirectToPage("/Login");
            }

            // Lấy thông tin sinh viên để tính GPA và ID
            var student = await _studentService.GetByStudentNumberAsync(username);
            if (student != null)
            {
                CurrentGPA = student.GPA ?? 0;

                // Lấy danh sách điểm và lọc theo ID sinh viên
                var all = await _enrollService.GetAllAsync();
                Transcript = all.Where(e => e.StudentId == student.Id).ToList();
            }

            return Page();
        }
    }
}