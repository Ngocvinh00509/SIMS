using Microsoft.AspNetCore.Mvc;
using SIMS.Services.DTOs;
using SIMS.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SIMS.Api.Controllers
{
    /// <summary>
    /// Improved API Controller for Student Management with comprehensive error handling
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ImprovedStudentsController : ControllerBase
    {
        private readonly IStudentService _studentSvc;
        private readonly ILogger<ImprovedStudentsController> _logger;

        public ImprovedStudentsController(
            IStudentService studentSvc,
            ILogger<ImprovedStudentsController> logger)
        {
            _studentSvc = studentSvc ?? throw new ArgumentNullException(nameof(studentSvc));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Get all students
        /// </summary>
        /// <returns>List of all students</returns>
        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<StudentDto>))]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                _logger.LogInformation("GET all students requested");
                var all = await _studentSvc.GetAllAsync();
                return Ok(all);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all students");
                return StatusCode(500, new { error = "An error occurred while retrieving students", details = ex.Message });
            }
        }

        /// <summary>
        /// Get student by ID
        /// </summary>
        /// <param name="id">Student ID</param>
        /// <returns>Student data</returns>
        [HttpGet("{id:int}")]
        [ProducesResponseType(200, Type = typeof(StudentDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                if (id <= 0)
                {
                    _logger.LogWarning("Invalid student ID requested: {Id}", id);
                    return BadRequest(new { error = "Student ID must be greater than 0" });
                }

                _logger.LogInformation("GET student by ID: {Id}", id);
                var s = await _studentSvc.GetByIdAsync(id);
                
                if (s == null)
                {
                    _logger.LogWarning("Student not found: {Id}", id);
                    return NotFound(new { error = $"Student with ID {id} not found" });
                }
                
                return Ok(s);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving student {Id}", id);
                return StatusCode(500, new { error = "An error occurred while retrieving the student", details = ex.Message });
            }
        }

        /// <summary>
        /// Get student by student number
        /// </summary>
        /// <param name="studentNumber">Student number (e.g., SV001)</param>
        /// <returns>Student data</returns>
        [HttpGet("by-number/{studentNumber}")]
        [ProducesResponseType(200, Type = typeof(StudentDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetByNumber(string studentNumber)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(studentNumber))
                {
                    _logger.LogWarning("GetByNumber called with empty student number");
                    return BadRequest(new { error = "Student number cannot be empty" });
                }

                _logger.LogInformation("GET student by number: {StudentNumber}", studentNumber);
                var s = await _studentSvc.GetByStudentNumberAsync(studentNumber);
                
                if (s == null)
                {
                    _logger.LogWarning("Student not found: {StudentNumber}", studentNumber);
                    return NotFound(new { error = $"Student with number '{studentNumber}' not found" });
                }
                
                return Ok(s);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving student {StudentNumber}", studentNumber);
                return StatusCode(500, new { error = "An error occurred while retrieving the student", details = ex.Message });
            }
        }

        /// <summary>
        /// Create a new student
        /// </summary>
        /// <param name="dto">Student data</param>
        /// <returns>Created student data</returns>
        [HttpPost]
        [ProducesResponseType(201, Type = typeof(StudentDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(422)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> Create([FromBody] StudentDto dto)
        {
            try
            {
                if (dto == null)
                {
                    _logger.LogWarning("Create called with null StudentDto");
                    return BadRequest(new { error = "Student data cannot be null" });
                }

                _logger.LogInformation("POST new student: {FullName}", dto.FullName);
                var created = await _studentSvc.CreateAsync(dto);
                
                return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Validation error creating student");
                return UnprocessableEntity(new { error = "Validation failed", details = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Business logic error creating student");
                return BadRequest(new { error = "Cannot create student", details = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating student");
                return StatusCode(500, new { error = "An error occurred while creating the student", details = ex.Message });
            }
        }

        /// <summary>
        /// Update an existing student
        /// </summary>
        /// <param name="id">Student ID</param>
        /// <param name="dto">Updated student data</param>
        /// <returns>No content on success</returns>
        [HttpPut("{id:int}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(422)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> Update(int id, [FromBody] StudentDto dto)
        {
            try
            {
                if (id <= 0)
                {
                    _logger.LogWarning("Update called with invalid ID: {Id}", id);
                    return BadRequest(new { error = "Student ID must be greater than 0" });
                }

                if (dto == null)
                {
                    _logger.LogWarning("Update called with null StudentDto");
                    return BadRequest(new { error = "Student data cannot be null" });
                }

                _logger.LogInformation("PUT update student: {Id}", id);
                await _studentSvc.UpdateAsync(id, dto);
                
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Validation error updating student {Id}", id);
                return UnprocessableEntity(new { error = "Validation failed", details = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Business logic error updating student {Id}", id);
                return NotFound(new { error = "Cannot update student", details = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating student {Id}", id);
                return StatusCode(500, new { error = "An error occurred while updating the student", details = ex.Message });
            }
        }

        /// <summary>
        /// Delete a student
        /// </summary>
        /// <param name="id">Student ID</param>
        /// <returns>No content on success</returns>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (id <= 0)
                {
                    _logger.LogWarning("Delete called with invalid ID: {Id}", id);
                    return BadRequest(new { error = "Student ID must be greater than 0" });
                }

                _logger.LogInformation("DELETE student: {Id}", id);
                await _studentSvc.DeleteAsync(id);
                
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Student not found for delete: {Id}", id);
                return NotFound(new { error = "Cannot delete student", details = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting student {Id}", id);
                return StatusCode(500, new { error = "An error occurred while deleting the student", details = ex.Message });
            }
        }

        /// <summary>
        /// Get GPA for a student
        /// </summary>
        /// <param name="id">Student ID</param>
        /// <returns>GPA value</returns>
        [HttpGet("{id:int}/gpa")]
        [ProducesResponseType(200, Type = typeof(object))]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetGpa(int id)
        {
            try
            {
                if (id <= 0)
                {
                    _logger.LogWarning("GetGpa called with invalid ID: {Id}", id);
                    return BadRequest(new { error = "Student ID must be greater than 0" });
                }

                _logger.LogInformation("GET GPA for student: {Id}", id);
                var gpa = await _studentSvc.CalculateGPAAsync(id);
                
                if (gpa == null)
                {
                    // Check if student exists
                    var student = await _studentSvc.GetByIdAsync(id);
                    if (student == null)
                        return NotFound(new { error = $"Student with ID {id} not found" });
                    
                    return Ok(new { GPA = (double?)null, Message = "No grades found for this student" });
                }
                
                return Ok(new { GPA = gpa });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving GPA for student {Id}", id);
                return StatusCode(500, new { error = "An error occurred while calculating GPA", details = ex.Message });
            }
        }
    }
}
