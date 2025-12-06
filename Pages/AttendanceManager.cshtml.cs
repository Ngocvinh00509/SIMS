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
    public class AttendanceManagerModel : PageModel
    {
        private readonly IClassService _classService; // Dùng ClassService
        public AttendanceManagerModel(IClassService c) { _classService = c; }

        public List<ClassDto> Classes { get; set; } // List Classes

        public async Task<IActionResult> OnGetAsync()
        {
            var role = HttpContext.Session.GetString("Role");
            var userId = HttpContext.Session.GetInt32("UserId");

            if (string.IsNullOrEmpty(role)) return RedirectToPage("/Login");

            var allClasses = await _classService.GetAllAsync();

            if (role == "Faculty" && userId.HasValue)
            {
                // LỌC: Chỉ lấy LỚP có FacultyId trùng với người đăng nhập
                Classes = allClasses.Where(c => c.FacultyId == userId.Value).ToList();
            }
            else
            {
                Classes = allClasses.ToList();
            }
            return Page();
        }
    }
}