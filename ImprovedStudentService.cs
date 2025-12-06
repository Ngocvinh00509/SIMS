using SIMS.Core.Entities;
using SIMS.Core.Interfaces;
using SIMS.Services.DTOs;
using SIMS.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SIMS.Services.Services
{
    /// <summary>
    /// Improved StudentService with validation, error handling, and better logging
    /// </summary>
    public class ImprovedStudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepo;
        private readonly IRepository<Enrollment> _enrollmentRepo;
        private readonly ILogger<ImprovedStudentService> _logger;

        public ImprovedStudentService(
            IStudentRepository studentRepo, 
            IRepository<Enrollment> enrollmentRepo,
            ILogger<ImprovedStudentService> logger)
        {
            _studentRepo = studentRepo ?? throw new ArgumentNullException(nameof(studentRepo));
            _enrollmentRepo = enrollmentRepo ?? throw new ArgumentNullException(nameof(enrollmentRepo));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        #region Private Helper Methods

        /// <summary>
        /// Map Student entity to StudentDto with GPA calculation
        /// </summary>
        private StudentDto MapToDto(Student s, double? gpa)
        {
            if (s == null)
            {
                _logger.LogWarning("Attempted to map null Student entity");
                throw new ArgumentNullException(nameof(s));
            }

            return new StudentDto
            {
                Id = s.Id,
                StudentNumber = s.StudentNumber,
                FullName = s.FullName,
                Email = s.Email,
                Password = s.Password,
                Department = s.Department,
                PhoneNumber = s.PhoneNumber,
                Address = s.Address,
                Gender = s.Gender,
                DateOfBirth = s.DateOfBirth,
                EnrollmentDate = s.EnrollmentDate,
                ClassName = s.ClassName,
                AdvisorName = s.AdvisorName,
                IsActive = s.IsActive,
                GPA = gpa
            };
        }

        /// <summary>
        /// Validate email format
        /// </summary>
        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Validate phone number format (basic)
        /// </summary>
        private bool IsValidPhoneNumber(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return true; // Phone is optional
            
            // Remove all non-digit characters
            string digits = Regex.Replace(phone, @"\D", "");
            
            // Accept 10-11 digit numbers
            return digits.Length >= 10 && digits.Length <= 15;
        }

        /// <summary>
        /// Validate date of birth (not in future, reasonable age)
        /// </summary>
        private bool IsValidDateOfBirth(DateTime? dob)
        {
            if (!dob.HasValue) return true; // Optional field
            
            if (dob.Value > DateTime.UtcNow)
            {
                _logger.LogWarning("Invalid DOB: {Dob} is in the future", dob);
                return false;
            }
            
            // Student should be at least 16 years old
            var age = DateTime.UtcNow.Year - dob.Value.Year;
            if (age < 16)
            {
                _logger.LogWarning("Student too young: {Age} years old", age);
                return false;
            }
            
            // Student should not be older than 100 years
            if (age > 100)
            {
                _logger.LogWarning("Student too old: {Age} years old", age);
                return false;
            }
            
            return true;
        }

        /// <summary>
        /// Calculate GPA from enrollments
        /// </summary>
        private async Task<double?> CalculateGPAInternalAsync(int studentId)
        {
            try
            {
                var enrollments = await _enrollmentRepo.GetAllAsync();
                var studentGrades = enrollments
                    .Where(e => e.StudentId == studentId && e.Grade.HasValue)
                    .Select(e => e.Grade!.Value)
                    .ToList();

                if (!studentGrades.Any()) return null;
                return studentGrades.Average();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating GPA for student {StudentId}", studentId);
                return null;
            }
        }

        #endregion

        #region Public Methods

        public async Task<IEnumerable<StudentDto>> GetAllAsync()
        {
            try
            {
                _logger.LogInformation("Retrieving all students");
                var students = await _studentRepo.GetAllAsync();
                var enrollments = await _enrollmentRepo.GetAllAsync();

                var result = students.Select(s =>
                {
                    var grades = enrollments
                        .Where(e => e.StudentId == s.Id && e.Grade.HasValue)
                        .Select(e => e.Grade!.Value);
                    double? gpa = grades.Any() ? grades.Average() : null;
                    return MapToDto(s, gpa);
                }).ToList();

                _logger.LogInformation("Successfully retrieved {Count} students", result.Count);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all students");
                throw;
            }
        }

        public async Task<StudentDto?> GetByIdAsync(int id)
        {
            try
            {
                _logger.LogInformation("Retrieving student with ID: {Id}", id);
                var s = await _studentRepo.GetByIdAsync(id);
                
                if (s == null)
                {
                    _logger.LogWarning("Student with ID {Id} not found", id);
                    return null;
                }
                
                var gpa = await CalculateGPAInternalAsync(s.Id);
                return MapToDto(s, gpa);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving student {Id}", id);
                throw;
            }
        }

        public async Task<StudentDto?> GetByStudentNumberAsync(string studentNumber)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(studentNumber))
                {
                    _logger.LogWarning("GetByStudentNumber called with empty student number");
                    return null;
                }

                _logger.LogInformation("Retrieving student with number: {StudentNumber}", studentNumber);
                var s = await _studentRepo.GetByStudentNumberAsync(studentNumber);
                
                if (s == null)
                {
                    _logger.LogWarning("Student with number {StudentNumber} not found", studentNumber);
                    return null;
                }
                
                var gpa = await CalculateGPAInternalAsync(s.Id);
                return MapToDto(s, gpa);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving student {StudentNumber}", studentNumber);
                throw;
            }
        }

        public async Task<StudentDto> CreateAsync(StudentDto dto)
        {
            try
            {
                if (dto == null)
                {
                    _logger.LogWarning("CreateAsync called with null StudentDto");
                    throw new ArgumentNullException(nameof(dto), "Student data cannot be null");
                }

                // Validate required fields
                if (string.IsNullOrWhiteSpace(dto.FullName))
                    throw new ArgumentException("Full name is required", nameof(dto.FullName));

                if (string.IsNullOrWhiteSpace(dto.Email))
                    throw new ArgumentException("Email is required", nameof(dto.Email));

                // Validate email format
                if (!IsValidEmail(dto.Email))
                    throw new ArgumentException("Invalid email format", nameof(dto.Email));

                // Validate phone format if provided
                if (!string.IsNullOrEmpty(dto.PhoneNumber) && !IsValidPhoneNumber(dto.PhoneNumber))
                    throw new ArgumentException("Invalid phone number format", nameof(dto.PhoneNumber));

                // Validate date of birth
                if (!IsValidDateOfBirth(dto.DateOfBirth))
                    throw new ArgumentException("Invalid date of birth", nameof(dto.DateOfBirth));

                // Check for duplicate email
                var existingByEmail = await _studentRepo.GetAllAsync();
                if (existingByEmail.Any(s => s.Email.Equals(dto.Email, StringComparison.OrdinalIgnoreCase)))
                {
                    _logger.LogWarning("Attempted to create student with duplicate email: {Email}", dto.Email);
                    throw new InvalidOperationException($"A student with email '{dto.Email}' already exists");
                }

                // Generate student number if needed
                if (string.IsNullOrEmpty(dto.StudentNumber) || dto.StudentNumber == "AUTO")
                {
                    var all = await _studentRepo.GetAllAsync();
                    int max = all.Any() ? all.Max(x => x.Id) : 0;
                    dto.StudentNumber = $"SV{(max + 1):D3}";
                    _logger.LogInformation("Generated student number: {StudentNumber}", dto.StudentNumber);
                }

                // Check for duplicate student number
                if (existingByEmail.Any(s => s.StudentNumber == dto.StudentNumber))
                {
                    _logger.LogWarning("Attempted to create student with duplicate number: {StudentNumber}", dto.StudentNumber);
                    throw new InvalidOperationException($"Student number '{dto.StudentNumber}' already exists");
                }

                var student = new Student
                {
                    FullName = dto.FullName.Trim(),
                    Email = dto.Email.Trim().ToLower(),
                    StudentNumber = dto.StudentNumber,
                    Password = dto.Password ?? "123456",
                    Role = "Student",
                    Department = dto.Department,
                    PhoneNumber = dto.PhoneNumber?.Trim() ?? "",
                    Address = dto.Address?.Trim() ?? "",
                    Gender = dto.Gender ?? "",
                    DateOfBirth = dto.DateOfBirth,
                    EnrollmentDate = dto.EnrollmentDate != default ? dto.EnrollmentDate : DateTime.UtcNow,
                    ClassName = dto.ClassName ?? "",
                    AdvisorName = dto.AdvisorName ?? "",
                    IsActive = dto.IsActive
                };

                await _studentRepo.AddAsync(student);
                _logger.LogInformation("Successfully created student: {StudentNumber} - {FullName}", student.StudentNumber, student.FullName);

                dto.Id = student.Id;
                return dto;
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Validation error creating student");
                throw;
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Business logic error creating student");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating student");
                throw;
            }
        }

        public async Task UpdateAsync(int id, StudentDto dto)
        {
            try
            {
                if (dto == null)
                {
                    _logger.LogWarning("UpdateAsync called with null StudentDto");
                    throw new ArgumentNullException(nameof(dto));
                }

                // Validate required fields
                if (string.IsNullOrWhiteSpace(dto.FullName))
                    throw new ArgumentException("Full name is required", nameof(dto.FullName));

                if (string.IsNullOrWhiteSpace(dto.Email))
                    throw new ArgumentException("Email is required", nameof(dto.Email));

                // Validate email format
                if (!IsValidEmail(dto.Email))
                    throw new ArgumentException("Invalid email format", nameof(dto.Email));

                // Validate phone format if provided
                if (!string.IsNullOrEmpty(dto.PhoneNumber) && !IsValidPhoneNumber(dto.PhoneNumber))
                    throw new ArgumentException("Invalid phone number format", nameof(dto.PhoneNumber));

                // Validate date of birth
                if (!IsValidDateOfBirth(dto.DateOfBirth))
                    throw new ArgumentException("Invalid date of birth", nameof(dto.DateOfBirth));

                var s = await _studentRepo.GetByIdAsync(id);
                if (s == null)
                {
                    _logger.LogWarning("Attempted to update non-existent student {Id}", id);
                    throw new InvalidOperationException($"Student with ID {id} not found");
                }

                // Check for duplicate email (if email changed)
                if (!s.Email.Equals(dto.Email, StringComparison.OrdinalIgnoreCase))
                {
                    var allStudents = await _studentRepo.GetAllAsync();
                    if (allStudents.Any(st => st.Id != id && st.Email.Equals(dto.Email, StringComparison.OrdinalIgnoreCase)))
                    {
                        _logger.LogWarning("Attempted to update student {Id} with duplicate email: {Email}", id, dto.Email);
                        throw new InvalidOperationException($"A student with email '{dto.Email}' already exists");
                    }
                }

                // Update fields
                s.FullName = dto.FullName.Trim();
                s.Email = dto.Email.Trim().ToLower();
                s.Department = dto.Department;
                s.PhoneNumber = dto.PhoneNumber?.Trim() ?? "";
                s.Address = dto.Address?.Trim() ?? "";
                s.Gender = dto.Gender ?? "";
                s.DateOfBirth = dto.DateOfBirth;
                s.EnrollmentDate = dto.EnrollmentDate != default ? dto.EnrollmentDate : s.EnrollmentDate;
                s.ClassName = dto.ClassName ?? "";
                s.AdvisorName = dto.AdvisorName ?? "";
                s.IsActive = dto.IsActive;

                await Task.Run(() => _studentRepo.Update(s));
                _logger.LogInformation("Successfully updated student {Id}: {FullName}", id, s.FullName);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Validation error updating student {Id}", id);
                throw;
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Business logic error updating student {Id}", id);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating student {Id}", id);
                throw;
            }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                var s = await _studentRepo.GetByIdAsync(id);
                if (s == null)
                {
                    _logger.LogWarning("Attempted to delete non-existent student {Id}", id);
                    throw new InvalidOperationException($"Student with ID {id} not found");
                }

                await Task.Run(() => _studentRepo.Remove(s));
                _logger.LogInformation("Successfully deleted student {Id}: {FullName}", id, s.FullName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting student {Id}", id);
                throw;
            }
        }

        public async Task<double?> CalculateGPAAsync(int studentId)
        {
            return await CalculateGPAInternalAsync(studentId);
        }

        #endregion
    }
}
