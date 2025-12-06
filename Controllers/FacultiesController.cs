using Microsoft.AspNetCore.Mvc;
using SIMS.Services.DTOs;
using SIMS.Services.Interfaces;
using System.Threading.Tasks;

namespace SIMS.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FacultiesController : ControllerBase
    {
        private readonly IFacultyService _facultyService;

        public FacultiesController(IFacultyService facultyService)
        {
            _facultyService = facultyService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _facultyService.GetAllAsync());
        }

        // --- API MỚI: LẤY CHI TIẾT GIẢNG VIÊN ---
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var f = await _facultyService.GetByIdAsync(id);
            if (f == null) return NotFound();
            return Ok(f);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] FacultyDto dto)
        {
            var created = await _facultyService.CreateAsync(dto);
            return Ok(created);
        }

        // --- API MỚI: CẬP NHẬT ---
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] FacultyDto dto)
        {
            await _facultyService.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _facultyService.DeleteAsync(id);
            return NoContent();
        }
    }
}