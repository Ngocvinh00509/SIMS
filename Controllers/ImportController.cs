using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SIMS.Services.Interfaces;
using System.Threading.Tasks;

namespace SIMS.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ImportController : ControllerBase
    {
        private readonly ICsvImportService _importSvc;

        public ImportController(ICsvImportService importSvc)
        {
            _importSvc = importSvc;
        }

        [HttpPost("students")]
       
        public async Task<IActionResult> ImportStudents(IFormFile file)
        {
            if (file == null) return BadRequest("No file uploaded.");
            var added = await _importSvc.ImportStudentsFromCsvAsync(file);
            return Ok(new { Added = added });
        }
    }
}