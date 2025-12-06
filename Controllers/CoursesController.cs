using Microsoft.AspNetCore.Mvc;
using SIMS.Services.DTOs;
using SIMS.Services.Interfaces;
using System.Threading.Tasks;

namespace SIMS.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public CoursesController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _courseService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var c = await _courseService.GetByIdAsync(id);
            return c != null ? Ok(c) : NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CourseDto dto)
        {
            if (dto == null) return BadRequest("Invalid data.");

            // Kiểm tra trùng mã
            if (await _courseService.IsCourseCodeExistsAsync(dto.CourseCode))
            {
                return BadRequest($"Course Code '{dto.CourseCode}' already exists!");
            }

            var created = await _courseService.CreateAsync(dto);
            return Ok(created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CourseDto dto)
        {
            await _courseService.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _courseService.DeleteAsync(id);
            return NoContent();
        }
    }
}