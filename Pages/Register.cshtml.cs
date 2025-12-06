using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SIMS.Api.Pages
{
    public class RegisterModel : PageModel
    {
        public IActionResult OnGet()
        {
            // Register functionality is disabled - redirect to login
            return Redirect("/Login");
        }
    }
}
