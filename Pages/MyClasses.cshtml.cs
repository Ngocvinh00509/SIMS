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
    public class MyClassesModel : PageModel
    {
        private readonly IClassService _classService;

        public MyClassesModel(IClassService classService)
        {
            _classService = classService;
        }

        public List<ClassDto> MyClassList { get; set; } = new List<ClassDto>();

        public async Task<IActionResult> OnGetAsync()
        {
            var role = HttpContext.Session.GetString("Role");
            var userId = HttpContext.Session.GetInt32("UserId"); // ID của Faculty trong CSV

            if (role != "Faculty" || !userId.HasValue) return RedirectToPage("/Login");

            // Lấy tất cả lớp
            var allClasses = await _classService.GetAllAsync();

            // Lọc lớp do giảng viên này dạy
            MyClassList = allClasses.Where(c => c.FacultyId == userId.Value).ToList();

            return Page();
        }
    }
}