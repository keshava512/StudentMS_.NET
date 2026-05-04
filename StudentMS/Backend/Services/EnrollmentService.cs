using Microsoft.EntityFrameworkCore;
using StudentMS.Data;
using StudentMS.DTOs;
using StudentMS.Models;

namespace StudentMS.Services
{
    public interface IEnrollmentService
    {
        Task<List<EnrollmentResponseDto>> GetAllAsync();
        Task<List<EnrollmentResponseDto>> GetByStudentAsync(int studentId);
        Task<List<EnrollmentResponseDto>> GetByCourseAsync(int courseId);
        Task<(bool Success, string Message, EnrollmentResponseDto? Data)> CreateAsync(CreateEnrollmentDto dto);
        Task<(bool Success, string Message)> DeleteAsync(int id);
    }

    public class EnrollmentService : IEnrollmentService
    {
        private readonly AppDbContext _db;
        private readonly ILogger<EnrollmentService> _logger;

        public EnrollmentService(AppDbContext db, ILogger<EnrollmentService> logger)
        {
            _db     = db;
            _logger = logger;
        }

        public async Task<List<EnrollmentResponseDto>> GetAllAsync()
        {
            _logger.LogInformation("Fetching all enrollments");

            return await _db.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .Select(e => new EnrollmentResponseDto
                {
                    Id          = e.Id,
                    StudentId   = e.StudentId,
                    StudentName = e.Student.Name,
                    CourseId    = e.CourseId,
                    CourseName  = e.Course.CourseName,
                    EnrolledOn  = e.EnrolledOn
                })
                .OrderByDescending(e => e.EnrolledOn)
                .ToListAsync();
        }

        public async Task<List<EnrollmentResponseDto>> GetByStudentAsync(int studentId)
        {
            // FIX: Null check — verify student exists before querying
            bool studentExists = await _db.Students.AnyAsync(s => s.Id == studentId);
            if (!studentExists)
            {
                _logger.LogWarning("GetByStudent: Student ID {Id} not found", studentId);
                return new List<EnrollmentResponseDto>();
            }

            return await _db.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .Where(e => e.StudentId == studentId)
                .Select(e => new EnrollmentResponseDto
                {
                    Id          = e.Id,
                    StudentId   = e.StudentId,
                    StudentName = e.Student.Name,
                    CourseId    = e.CourseId,
                    CourseName  = e.Course.CourseName,
                    EnrolledOn  = e.EnrolledOn
                })
                .ToListAsync();
        }

        public async Task<List<EnrollmentResponseDto>> GetByCourseAsync(int courseId)
        {
            bool courseExists = await _db.Courses.AnyAsync(c => c.Id == courseId);
            if (!courseExists)
            {
                _logger.LogWarning("GetByCourse: Course ID {Id} not found", courseId);
                return new List<EnrollmentResponseDto>();
            }

            return await _db.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .Where(e => e.CourseId == courseId)
                .Select(e => new EnrollmentResponseDto
                {
                    Id          = e.Id,
                    StudentId   = e.StudentId,
                    StudentName = e.Student.Name,
                    CourseId    = e.CourseId,
                    CourseName  = e.Course.CourseName,
                    EnrolledOn  = e.EnrolledOn
                })
                .ToListAsync();
        }

        public async Task<(bool Success, string Message, EnrollmentResponseDto? Data)> CreateAsync(CreateEnrollmentDto dto)
        {
            // FIX: Validate student exists — explicit null check, not just AnyAsync
            var student = await _db.Students.FindAsync(dto.StudentId);
            if (student is null)
            {
                _logger.LogWarning("Enroll: Student ID {Id} not found", dto.StudentId);
                return (false, $"Student with ID {dto.StudentId} not found.", null);
            }

            // FIX: Validate course exists
            var course = await _db.Courses.FindAsync(dto.CourseId);
            if (course is null)
            {
                _logger.LogWarning("Enroll: Course ID {Id} not found", dto.CourseId);
                return (false, $"Course with ID {dto.CourseId} not found.", null);
            }

            // Pre-check for duplicate enrollment (fast path)
            bool alreadyEnrolled = await _db.Enrollments
                .AnyAsync(e => e.StudentId == dto.StudentId && e.CourseId == dto.CourseId);

            if (alreadyEnrolled)
            {
                _logger.LogWarning(
                    "Enroll: Duplicate enrollment — Student={SId} Course={CId}", dto.StudentId, dto.CourseId);
                return (false, $"'{student.Name}' is already enrolled in '{course.CourseName}'.", null);
            }

            var enrollment = new Enrollment
            {
                StudentId  = dto.StudentId,
                CourseId   = dto.CourseId,
                EnrolledOn = DateTime.UtcNow
            };

            _db.Enrollments.Add(enrollment);

            try
            {
                await _db.SaveChangesAsync();
                _logger.LogInformation(
                    "Enrollment created — ID={Id}, Student={SId}, Course={CId}",
                    enrollment.Id, dto.StudentId, dto.CourseId);
            }
            // FIX #5: Catch race condition — DB composite UNIQUE (StudentId, CourseId) rejects
            // a concurrent duplicate even if the AnyAsync check passed simultaneously.
            catch (DbUpdateException ex) when (
                ex.InnerException?.Message.Contains("Duplicate entry", StringComparison.OrdinalIgnoreCase) == true ||
                ex.InnerException?.Message.Contains("UNIQUE",          StringComparison.OrdinalIgnoreCase) == true)
            {
                _logger.LogWarning(
                    "Enroll: Race condition — duplicate enrollment Student={SId} Course={CId}",
                    dto.StudentId, dto.CourseId);
                return (false, $"'{student.Name}' is already enrolled in '{course.CourseName}'.", null);
            }

            var result = new EnrollmentResponseDto
            {
                Id          = enrollment.Id,
                StudentId   = enrollment.StudentId,
                StudentName = student.Name,
                CourseId    = enrollment.CourseId,
                CourseName  = course.CourseName,
                EnrolledOn  = enrollment.EnrolledOn
            };

            return (true, $"'{student.Name}' enrolled in '{course.CourseName}' successfully.", result);
        }

        public async Task<(bool Success, string Message)> DeleteAsync(int id)
        {
            // FIX: Null check before remove
            var enrollment = await _db.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (enrollment is null)
            {
                _logger.LogWarning("Delete: Enrollment ID {Id} not found", id);
                return (false, $"Enrollment with ID {id} not found.");
            }

            _db.Enrollments.Remove(enrollment);
            await _db.SaveChangesAsync();

            _logger.LogInformation(
                "Enrollment removed — ID={Id}, Student={SName}, Course={CName}",
                id, enrollment.Student.Name, enrollment.Course.CourseName);

            return (true, $"Enrollment removed: '{enrollment.Student.Name}' from '{enrollment.Course.CourseName}'.");
        }
    }
}
