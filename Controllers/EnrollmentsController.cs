using Microsoft.AspNetCore.Mvc;
using SIMS.Services.DTOs;
using SIMS.Services.Interfaces;
using System;
using System.Threading.Tasks;

namespace SIMS.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentService _enrollSvc;

        public EnrollmentsController(IEnrollmentService enrollSvc)
        {
            _enrollSvc = enrollSvc;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _enrollSvc.GetAllAsync());
        }

        [HttpGet("student/{studentId}")]
        public async Task<IActionResult> GetByStudent(int studentId)
        {
            return Ok(await _enrollSvc.GetByStudentIdAsync(studentId));
        }

        [HttpPost]
        public async Task<IActionResult> Enroll([FromBody] EnrollmentDto dto)
        {
            // Kiểm tra dữ liệu đầu vào
            if (dto.StudentId <= 0 || dto.CourseId <= 0)
            {
                return BadRequest("Invalid Student ID or Course ID.");
            }

            try
            {
                var result = await _enrollSvc.EnrollStudentAsync(dto.StudentId, dto.CourseId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                // Trả về lỗi cụ thể để Frontend hiển thị
                return BadRequest(ex.Message);
            }
        }

        // API update 1 điểm (Cũ - Giữ lại để tương thích nếu cần)
        [HttpPut("{id}/grade")]
        public async Task<IActionResult> UpdateGrade(int id, [FromBody] double grade)
        {
            await _enrollSvc.UpdateGradeAsync(id, grade);
            return NoContent();
        }

        // API update full điểm thành phần (Mới)
        [HttpPut("{id}/full-grade")]
        public async Task<IActionResult> UpdateFullGrade(int id, [FromBody] GradeUpdateDto dto)
        {
            // Gọi hàm service 4 tham số
            await _enrollSvc.UpdateGradeAsync(id, dto.Attendance, dto.Midterm, dto.Final);
            return NoContent();
        }

        // API điểm danh
        [HttpPut("{id}/attendance")]
        public async Task<IActionResult> UpdateAttendance(int id, [FromBody] AttendanceUpdateDto dto)
        {
            await _enrollSvc.UpdateAttendanceAsync(id, dto.Status, dto.Date);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Unenroll(int id)
        {
            await _enrollSvc.UnenrollStudentAsync(id);
            return NoContent();
        }
    }

    // --- CÁC CLASS DTO PHỤ ---

    public class AttendanceUpdateDto
    {
        public string Status { get; set; } = "Not Yet";
        public DateTime? Date { get; set; }
    }

    public class GradeUpdateDto
    {
        public double Attendance { get; set; }
        public double Midterm { get; set; }
        public double Final { get; set; }
    }
}