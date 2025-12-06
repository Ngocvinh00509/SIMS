using Microsoft.AspNetCore.Mvc;
using SIMS.Services.DTOs;
using SIMS.Services.Interfaces;
using System.Threading.Tasks;

namespace SIMS.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomsController : ControllerBase
    {
        private readonly IRoomService _roomService;
        public RoomsController(IRoomService s) { _roomService = s; }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _roomService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var r = await _roomService.GetByIdAsync(id);
            return r != null ? Ok(r) : NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RoomDto dto)
        {
            await _roomService.CreateAsync(dto);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] RoomDto dto)
        {
            await _roomService.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _roomService.DeleteAsync(id);
            return NoContent();
        }
    }
}