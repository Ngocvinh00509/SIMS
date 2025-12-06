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
    public class FacultiesModel : PageModel
    {
        private readonly IFacultyService _facultyService;

        public FacultiesModel(IFacultyService facultyService)
        {
            _facultyService = facultyService;
        }

        public List<FacultyDto> Faculties { get; set; } = new List<FacultyDto>();

        [BindProperty(SupportsGet = true)]
        public string SearchTerm { get; set; }

        [BindProperty(SupportsGet = true)]
        public string DepartmentFilter { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var role = HttpContext.Session.GetString("Role");
            var myDept = HttpContext.Session.GetString("MyDepartment");

            // Cho phép cả Admin và FacultyAdmin
            if (role != "Admin" && role != "FacultyAdmin") return RedirectToPage("/Login");

            var all = await _facultyService.GetAllAsync();

            // --- LOGIC PHÂN QUYỀN ---
            if (role == "FacultyAdmin" && !string.IsNullOrEmpty(myDept))
            {
                // FacultyAdmin chỉ thấy giảng viên khoa mình
                all = all.Where(f => f.Department == myDept);

                // Tự động set filter hiển thị và khóa lại (nếu muốn giao diện biết)
                DepartmentFilter = myDept;
            }
            // ------------------------

            // Tìm kiếm
            if (!string.IsNullOrEmpty(SearchTerm))
            {
                string term = SearchTerm.ToLower();
                all = all.Where(f => f.FullName.ToLower().Contains(term) || f.StaffNumber.ToLower().Contains(term));
            }

            // Lọc theo Khoa (nếu là Super Admin chọn, hoặc FacultyAdmin đã bị force ở trên)
            if (!string.IsNullOrEmpty(DepartmentFilter))
            {
                all = all.Where(f => f.Department == DepartmentFilter);
            }

            Faculties = all.ToList();
            return Page();
        }
    }
}