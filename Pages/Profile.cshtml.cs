using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Services.Interfaces;
using SIMS.Services.DTOs;

namespace SIMS.Api.Pages
{
    public class ProfileModel : PageModel
    {
        private readonly IStudentService _studentService;
        public ProfileModel(IStudentService s) { _studentService = s; }
        public StudentDto StudentInfo { get; set; }
        public string Message { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var username = HttpContext.Session.GetString("Username");
            var role = HttpContext.Session.GetString("Role");
            if (string.IsNullOrEmpty(username) || role != "Student") return RedirectToPage("/Login");
            StudentInfo = await _studentService.GetByStudentNumberAsync(username);
            if (StudentInfo == null) Message = "Profile not found.";
            return Page();
        }
    }
}