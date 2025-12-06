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
    public class ClassStudentsModel : PageModel
    {
        private readonly IEnrollmentService _enrollService;
        private readonly IClassService _classService;

        public ClassStudentsModel(IEnrollmentService e, IClassService c)
        {
            _enrollService = e; _classService = c;
        }

        public ClassDto CurrentClass { get; set; }
        public List<EnrollmentDto> StudentList { get; set; }

        public async Task<IActionResult> OnGetAsync(int classId)
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin" && role != "Faculty") return RedirectToPage("/Login");

            // Lấy thông tin lớp
            CurrentClass = await _classService.GetByIdAsync(classId);
            if (CurrentClass == null) return NotFound();

            // Lấy danh sách Enrollment trong lớp này
            var allEnrollments = await _enrollService.GetAllAsync();

            // Lọc theo ClassId (Bạn cần đảm bảo EnrollmentDto có field ClassId, 
            // hoặc lọc theo cách khác nếu chưa có. 
            // Ở bước trước ta đã lưu ClassName vào Student, ta có thể lọc theo Student.ClassName)
            // Cách tốt nhất: Lọc trong Enrollments nếu có ClassId. 
            // Nếu chưa có ClassId trong EnrollmentDto, ta lọc theo Student.ClassName

            // Giả sử EnrollmentDto chưa có ClassId, ta dùng StudentName/Number
            // Cách chuẩn: Dùng EnrollmentService lấy về, trong đó đã có ClassCode.

            StudentList = allEnrollments.Where(e => e.ClassCode == CurrentClass.ClassCode).ToList();

            return Page();
        }
    }
}