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
    public class RoomsModel : PageModel
    {
        private readonly IRoomService _roomService;
        public RoomsModel(IRoomService s) { _roomService = s; }
        public List<RoomDto> Rooms { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            if (HttpContext.Session.GetString("Role") != "Admin") return RedirectToPage("/Login");
            Rooms = (await _roomService.GetAllAsync()).ToList();
            return Page();
        }
    }
}