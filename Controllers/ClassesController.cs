using Microsoft.AspNetCore.Mvc;
using SIMS.Services.DTOs;
using SIMS.Services.Interfaces;
using System.Threading.Tasks;

namespace SIMS.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClassesController : ControllerBase
    {
        private readonly IClassService _classSvc;
        public ClassesController(IClassService s) { _classSvc = s; }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var c = await _classSvc.GetByIdAsync(id);
            return c != null ? Ok(c) : NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ClassDto dto)
        {
            await _classSvc.CreateAsync(dto);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ClassDto dto)
        {
            await _classSvc.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _classSvc.DeleteAsync(id);
            return NoContent();
        }
    }
}