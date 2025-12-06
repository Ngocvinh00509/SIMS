using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Services.Interfaces;
using SIMS.Core.Entities;
using SIMS.Core.Interfaces;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace SIMS.Api.Pages
{
    public class LoginModel : PageModel
    {
        private readonly IStudentRepository _studentRepo;
        private readonly IFacultyService _facultyService;
        private readonly IRepository<FacultyAdmin> _facultyAdminRepo; // Inject Repo này

        public LoginModel(
            IStudentRepository studentRepo,
            IFacultyService facultyService,
            IRepository<FacultyAdmin> facultyAdminRepo)
        {
            _studentRepo = studentRepo;
            _facultyService = facultyService;
            _facultyAdminRepo = facultyAdminRepo;
        }

        [BindProperty] public string Username { get; set; }
        [BindProperty] public string Password { get; set; }
        public string ErrorMessage { get; set; }

        public void OnGet()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("Role")))
                Response.Redirect("/Index");
        }

        public IActionResult OnGetLogout()
        {
            HttpContext.Session.Clear();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
            {
                ErrorMessage = "Please enter username and password.";
                return Page();
            }

            // 1. SUPER ADMIN
            if (Username == "admin" && Password == "123456")
            {
                HttpContext.Session.SetString("Role", "Admin");
                HttpContext.Session.SetString("Username", "Super Admin");
                return RedirectToPage("/Index");
            }

            // 2. FACULTY ADMIN 
            var fAdmins = await _facultyAdminRepo.GetAllAsync();
            var fAdmin = fAdmins.FirstOrDefault(a => a.Username == Username && a.Password == Password);
            if (fAdmin != null)
            {
                HttpContext.Session.SetString("Role", "FacultyAdmin"); 
                HttpContext.Session.SetString("Username", fAdmin.FullName);
                HttpContext.Session.SetString("MyDepartment", fAdmin.Department);
                return RedirectToPage("/Index");
            }

            // 3. FACULTY 
            var faculties = await _facultyService.GetAllAsync();
            var lecturer = faculties.FirstOrDefault(f => f.StaffNumber.ToLower() == Username.ToLower());
            if (lecturer != null && Password == "123456")
            {
                HttpContext.Session.SetString("Role", "Faculty");
                HttpContext.Session.SetString("Username", lecturer.StaffNumber);
                HttpContext.Session.SetInt32("UserId", lecturer.Id);
                HttpContext.Session.SetString("FullName", lecturer.FullName);
                return RedirectToPage("/Index");
            }

            // 4. STUDENT
            var student = await _studentRepo.GetByStudentNumberAsync(Username);
            if (student != null && (student.Password == Password || Password == "123456"))
            {
                HttpContext.Session.SetString("Role", "Student");
                HttpContext.Session.SetString("Username", student.StudentNumber);
                return RedirectToPage("/Index");
            }

            ErrorMessage = "Incorrect Username or Password!";
            return Page();
        }
    }
}