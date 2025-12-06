using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Services.Interfaces;
using System.Threading.Tasks;

namespace SIMS.Api.Pages
{
    public class IndexModel : PageModel
    {
        // Khai báo các Service để lấy dữ liệu
        private readonly IStudentService _studentService;
        private readonly ICourseService _courseService;
        private readonly IEnrollmentService _enrollmentService;
        private readonly IFacultyService _facultyService;

        // Các biến để chứa dữ liệu hiển thị ra màn hình
        public int TotalStudents { get; set; }
        public int TotalCourses { get; set; }
        public int TotalEnrollments { get; set; }
        public int TotalFaculties { get; set; }

        public IndexModel(IStudentService s, ICourseService c, IEnrollmentService e, IFacultyService f)
        {
            _studentService = s;
            _courseService = c;
            _enrollmentService = e;
            _facultyService = f;
        }

        // This function runs when the web page is loaded
        public async Task OnGetAsync()
        {
            // Read data from CSV via Service
            var students = await _studentService.GetAllAsync();
            var courses = await _courseService.GetAllAsync();
            var enrollments = await _enrollmentService.GetAllAsync();
            var faculties = await _facultyService.GetAllAsync();

            // Assign quantity to variable to display
            TotalStudents = students.Count();
            TotalCourses = courses.Count();
            TotalEnrollments = enrollments.Count();
            TotalFaculties = faculties.Count();
        }
    }
}