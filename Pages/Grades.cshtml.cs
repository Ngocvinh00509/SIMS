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
    // The class is named GradeManagementModel to avoid name duplication errors with the Grades page
    public class GradeManagementModel : PageModel
    {
        private readonly IEnrollmentService _enrollService;

        public GradeManagementModel(IEnrollmentService s)
        {
            _enrollService = s;
        }

        public List<EnrollmentDto> GradeList { get; set; } = new List<EnrollmentDto>();

        public async Task<IActionResult> OnGetAsync()
        {
            // Check permissions: Only Admin and Faculty can access
            var role = HttpContext.Session.GetString("Role");
            if (string.IsNullOrEmpty(role) || (role != "Admin" && role != "Faculty"))
            {
                return RedirectToPage("/Login");
            }

            // Get the score list
            var allData = await _enrollService.GetAllAsync();

            
            GradeList = allData
                        .OrderBy(e => e.CourseCode)
                        .ThenBy(e => e.StudentNumber)
                        .ToList();

            return Page();
        }
    }
}