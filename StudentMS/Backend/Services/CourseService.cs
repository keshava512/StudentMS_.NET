using Microsoft.EntityFrameworkCore;
using StudentMS.Data;
using StudentMS.DTOs;
using StudentMS.Models;

namespace StudentMS.Services
{
    public interface ICourseService
    {
        Task<List<CourseResponseDto>> GetAllAsync();
        Task<CourseResponseDto?> GetByIdAsync(int id);
        Task<(bool Success, string Message, CourseResponseDto? Data)> CreateAsync(CreateCourseDto dto);
        Task<(bool Success, string Message)> UpdateAsync(int id, UpdateCourseDto dto);
        Task<(bool Success, string Message)> DeleteAsync(int id);
    }

    public class CourseService : ICourseService
    {
        private readonly AppDbContext _db;
        private readonly ILogger<CourseService> _logger;

        public CourseService(AppDbContext db, ILogger<CourseService> logger)
        {
            _db     = db;
            _logger = logger;
        }

        public async Task<List<CourseResponseDto>> GetAllAsync()
        {
            _logger.LogInformation("Fetching all courses");

            return await _db.Courses
                .Include(c => c.Enrollments)
                .Select(c => new CourseResponseDto
                {
                    Id              = c.Id,
                    CourseName      = c.CourseName,
                    Duration        = c.Duration,
                    Fees            = c.Fees,
                    EnrollmentCount = c.Enrollments.Count
                })
                .OrderBy(c => c.CourseName)
                .ToListAsync();
        }

        public async Task<CourseResponseDto?> GetByIdAsync(int id)
        {
            // FIX: Explicit null check BEFORE projection
            var course = await _db.Courses
                .Include(c => c.Enrollments)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course is null)
            {
                _logger.LogWarning("GetById: Course ID {Id} not found", id);
                return null;
            }

            return new CourseResponseDto
            {
                Id              = course.Id,
                CourseName      = course.CourseName,
                Duration        = course.Duration,
                Fees            = course.Fees,
                EnrollmentCount = course.Enrollments.Count
            };
        }

        public async Task<(bool Success, string Message, CourseResponseDto? Data)> CreateAsync(CreateCourseDto dto)
        {
            bool nameExists = await _db.Courses
                .AnyAsync(c => c.CourseName.ToLower() == dto.CourseName.Trim().ToLower());

            if (nameExists)
            {
                _logger.LogWarning("Create: Duplicate course name — {Name}", dto.CourseName);
                return (false, $"Course '{dto.CourseName}' already exists.", null);
            }

            var course = new Course
            {
                CourseName = dto.CourseName.Trim(),
                Duration   = dto.Duration,
                Fees       = dto.Fees
            };

            _db.Courses.Add(course);

            try
            {
                await _db.SaveChangesAsync();
                _logger.LogInformation("Course created — ID={Id}, Name={Name}", course.Id, course.CourseName);
            }
            // FIX: Catch race condition on concurrent inserts
            catch (DbUpdateException ex) when (
                ex.InnerException?.Message.Contains("Duplicate entry", StringComparison.OrdinalIgnoreCase) == true ||
                ex.InnerException?.Message.Contains("UNIQUE",          StringComparison.OrdinalIgnoreCase) == true)
            {
                _logger.LogWarning("Create: Race condition — duplicate course name {Name}", dto.CourseName);
                return (false, $"Course '{dto.CourseName}' already exists.", null);
            }

            var result = new CourseResponseDto
            {
                Id              = course.Id,
                CourseName      = course.CourseName,
                Duration        = course.Duration,
                Fees            = course.Fees,
                EnrollmentCount = 0
            };

            return (true, "Course created successfully.", result);
        }

        public async Task<(bool Success, string Message)> UpdateAsync(int id, UpdateCourseDto dto)
        {
            // FIX: Null check with early return
            var course = await _db.Courses.FindAsync(id);
            if (course is null)
            {
                _logger.LogWarning("Update: Course ID {Id} not found", id);
                return (false, $"Course with ID {id} not found.");
            }

            bool nameTaken = await _db.Courses
                .AnyAsync(c => c.CourseName.ToLower() == dto.CourseName.Trim().ToLower() && c.Id != id);

            if (nameTaken)
                return (false, $"Course name '{dto.CourseName}' is already used.");

            course.CourseName = dto.CourseName.Trim();
            course.Duration   = dto.Duration;
            course.Fees       = dto.Fees;

            try
            {
                await _db.SaveChangesAsync();
                _logger.LogInformation("Course updated — ID={Id}", id);
            }
            catch (DbUpdateException ex) when (
                ex.InnerException?.Message.Contains("Duplicate entry", StringComparison.OrdinalIgnoreCase) == true ||
                ex.InnerException?.Message.Contains("UNIQUE",          StringComparison.OrdinalIgnoreCase) == true)
            {
                _logger.LogWarning("Update: Race condition — duplicate name for course ID {Id}", id);
                return (false, $"Course name '{dto.CourseName}' is already used.");
            }

            return (true, "Course updated successfully.");
        }

        public async Task<(bool Success, string Message)> DeleteAsync(int id)
        {
            // FIX: Null check before remove
            var course = await _db.Courses
                .Include(c => c.Enrollments)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course is null)
            {
                _logger.LogWarning("Delete: Course ID {Id} not found", id);
                return (false, $"Course with ID {id} not found.");
            }

            int enrollCount = course.Enrollments.Count;

            // Cascade delete configured in AppDbContext — child Enrollments removed automatically
            _db.Courses.Remove(course);
            await _db.SaveChangesAsync();

            _logger.LogInformation(
                "Course deleted — ID={Id}, Name={Name}, Enrollments removed={Count}",
                id, course.CourseName, enrollCount);

            return (true, $"Course '{course.CourseName}' and {enrollCount} enrollment(s) deleted successfully.");
        }
    }
}
