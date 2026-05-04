using Microsoft.EntityFrameworkCore;
using StudentMS.Data;
using StudentMS.DTOs;
using StudentMS.Models;

namespace StudentMS.Services
{
    public interface IStudentService
    {
        Task<List<StudentResponseDto>> GetAllAsync();
        Task<StudentResponseDto?> GetByIdAsync(int id);
        Task<(bool Success, string Message, StudentResponseDto? Data)> CreateAsync(CreateStudentDto dto);
        Task<(bool Success, string Message)> UpdateAsync(int id, UpdateStudentDto dto);
        Task<(bool Success, string Message)> DeleteAsync(int id);
    }

    public class StudentService : IStudentService
    {
        private readonly AppDbContext _db;
        private readonly ILogger<StudentService> _logger;

        // FIX #1: Inject ILogger — service-level logging added throughout
        public StudentService(AppDbContext db, ILogger<StudentService> logger)
        {
            _db     = db;
            _logger = logger;
        }

        public async Task<List<StudentResponseDto>> GetAllAsync()
        {
            _logger.LogInformation("Fetching all students");

            return await _db.Students
                .Include(s => s.Enrollments)
                .Select(s => new StudentResponseDto
                {
                    Id              = s.Id,
                    Name            = s.Name,
                    Email           = s.Email,
                    Phone           = s.Phone,
                    DOB             = s.DOB,
                    EnrollmentCount = s.Enrollments.Count
                })
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        public async Task<StudentResponseDto?> GetByIdAsync(int id)
        {
            // FIX #2: Explicit null check BEFORE projection — no silent null crashes
            var student = await _db.Students
                .Include(s => s.Enrollments)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student is null)
            {
                _logger.LogWarning("GetById: Student ID {Id} not found", id);
                return null;
            }

            return new StudentResponseDto
            {
                Id              = student.Id,
                Name            = student.Name,
                Email           = student.Email,
                Phone           = student.Phone,
                DOB             = student.DOB,
                EnrollmentCount = student.Enrollments.Count
            };
        }

        public async Task<(bool Success, string Message, StudentResponseDto? Data)> CreateAsync(CreateStudentDto dto)
        {
            // Pre-check for duplicate email (fast path before DB write)
            bool emailExists = await _db.Students
                .AnyAsync(s => s.Email.ToLower() == dto.Email.Trim().ToLower());

            if (emailExists)
            {
                _logger.LogWarning("Create: Duplicate email attempt — {Email}", dto.Email);
                return (false, $"Email '{dto.Email}' is already registered.", null);
            }

            var student = new Student
            {
                Name  = dto.Name.Trim(),
                Email = dto.Email.Trim().ToLower(),
                Phone = dto.Phone?.Trim(),
                DOB   = dto.DOB
            };

            _db.Students.Add(student);

            try
            {
                await _db.SaveChangesAsync();
                _logger.LogInformation("Student created — ID={Id}, Email={Email}", student.Id, student.Email);
            }
            // FIX #3: Race condition guard — two concurrent POSTs with same email both pass AnyAsync,
            // but the DB UNIQUE constraint rejects the second write. Catch it cleanly.
            catch (DbUpdateException ex) when (
                ex.InnerException?.Message.Contains("Duplicate entry", StringComparison.OrdinalIgnoreCase) == true ||
                ex.InnerException?.Message.Contains("UNIQUE",          StringComparison.OrdinalIgnoreCase) == true)
            {
                _logger.LogWarning("Create: Race condition — duplicate email {Email}", dto.Email);
                return (false, $"Email '{dto.Email}' is already registered.", null);
            }

            var result = new StudentResponseDto
            {
                Id              = student.Id,
                Name            = student.Name,
                Email           = student.Email,
                Phone           = student.Phone,
                DOB             = student.DOB,
                EnrollmentCount = 0
            };

            return (true, "Student created successfully.", result);
        }

        public async Task<(bool Success, string Message)> UpdateAsync(int id, UpdateStudentDto dto)
        {
            // FIX #2: Null check with early return — no NullReferenceException downstream
            var student = await _db.Students.FindAsync(id);
            if (student is null)
            {
                _logger.LogWarning("Update: Student ID {Id} not found", id);
                return (false, $"Student with ID {id} not found.");
            }

            // Check email uniqueness (excluding this student's own current email)
            bool emailTaken = await _db.Students
                .AnyAsync(s => s.Email.ToLower() == dto.Email.Trim().ToLower() && s.Id != id);

            if (emailTaken)
                return (false, $"Email '{dto.Email}' is already used by another student.");

            student.Name  = dto.Name.Trim();
            student.Email = dto.Email.Trim().ToLower();
            student.Phone = dto.Phone?.Trim();
            student.DOB   = dto.DOB;

            try
            {
                await _db.SaveChangesAsync();
                _logger.LogInformation("Student updated — ID={Id}", id);
            }
            // FIX #3: Race condition guard on update as well
            catch (DbUpdateException ex) when (
                ex.InnerException?.Message.Contains("Duplicate entry", StringComparison.OrdinalIgnoreCase) == true ||
                ex.InnerException?.Message.Contains("UNIQUE",          StringComparison.OrdinalIgnoreCase) == true)
            {
                _logger.LogWarning("Update: Race condition — duplicate email for ID {Id}", id);
                return (false, $"Email '{dto.Email}' is already used by another student.");
            }

            return (true, "Student updated successfully.");
        }

        public async Task<(bool Success, string Message)> DeleteAsync(int id)
        {
            // FIX #2: Null check before remove
            var student = await _db.Students
                .Include(s => s.Enrollments)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student is null)
            {
                _logger.LogWarning("Delete: Student ID {Id} not found", id);
                return (false, $"Student with ID {id} not found.");
            }

            int enrollCount = student.Enrollments.Count;

            // FIX #4: Cascade delete is configured in AppDbContext (DeleteBehavior.Cascade).
            // EF removes child Enrollment rows automatically — no orphan records.
            _db.Students.Remove(student);
            await _db.SaveChangesAsync();

            _logger.LogInformation(
                "Student deleted — ID={Id}, Name={Name}, Enrollments removed={Count}",
                id, student.Name, enrollCount);

            return (true, $"Student '{student.Name}' and {enrollCount} enrollment(s) deleted successfully.");
        }
    }
}
