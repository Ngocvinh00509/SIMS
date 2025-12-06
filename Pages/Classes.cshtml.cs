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
    public class ClassesModel : PageModel
    {
        private readonly IClassService _classService;
        private readonly ICourseService _courseService;
        private readonly IFacultyService _facultyService;

        public ClassesModel(IClassService cs, ICourseService crs, IFacultyService fs)
        {
            _classService = cs; _courseService = crs; _facultyService = fs;
        }

        public List<ClassDto> Classes { get; set; }
        public List<CourseDto> CourseList { get; set; }
        public List<FacultyDto> FacultyList { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var role = HttpContext.Session.GetString("Role");
            var myDept = HttpContext.Session.GetString("MyDepartment");

            if (role != "Admin" && role != "FacultyAdmin") return RedirectToPage("/Login");

            var allClasses = await _classService.GetAllAsync();
            var allCourses = await _courseService.GetAllAsync();
            var allFaculties = await _facultyService.GetAllAsync();

            // --- LOGIC PHÂN QUYỀN ---
            if (role == "FacultyAdmin" && !string.IsNullOrEmpty(myDept))
            {
                // 1. Lọc danh sách môn học thuộc khoa này
                CourseList = allCourses.Where(c => c.Category == myDept).ToList();
                var allowedCourseIds = CourseList.Select(c => c.Id).ToList();

                // 2. Chỉ hiện các lớp thuộc các môn học của khoa này
                Classes = allClasses.Where(cl => allowedCourseIds.Contains(cl.CourseId)).ToList();

                // 3. Lọc danh sách giảng viên thuộc khoa này (để hiển thị trong dropdown tạo lớp)
                FacultyList = allFaculties.Where(f => f.Department == myDept).ToList();
            }
            else
            {
                // Super Admin thấy tất cả
                Classes = allClasses.ToList();
                CourseList = allCourses.ToList();
                FacultyList = allFaculties.ToList();
            }
            // ------------------------

            return Page();
        }
    }
}