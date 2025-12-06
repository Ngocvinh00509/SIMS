using Microsoft.AspNetCore.Mvc;
using SIMS.Services.DTOs;
using SIMS.Services.Interfaces;
using System.Threading.Tasks;

namespace SIMS.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentSvc;

        public StudentsController(IStudentService studentSvc)
        {
            _studentSvc = studentSvc;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var all = await _studentSvc.GetAllAsync();
            return Ok(all);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var s = await _studentSvc.GetByIdAsync(id);
            if (s == null) return NotFound();
            return Ok(s);
        }

        [HttpGet("by-number/{studentNumber}")]
        public async Task<IActionResult> GetByNumber(string studentNumber)
        {
            var s = await _studentSvc.GetByStudentNumberAsync(studentNumber);
            if (s == null) return NotFound();
            return Ok(s);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] StudentDto dto)
        {
            var created = await _studentSvc.CreateAsync(dto);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] StudentDto dto)
        {
            await _studentSvc.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _studentSvc.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("{id:int}/gpa")]
        public async Task<IActionResult> GetGpa(int id)
        {
            var gpa = await _studentSvc.CalculateGPAAsync(id);
            if (gpa == null) return NotFound();
            return Ok(new { GPA = gpa });
        }
    }
}