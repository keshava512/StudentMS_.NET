using System.ComponentModel.DataAnnotations;

namespace StudentMS.DTOs
{
    // ─── Student DTOs ───────────────────────────────────────────────────────────

    public class CreateStudentDto
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Invalid phone number")]
        [StringLength(15)]
        public string? Phone { get; set; }

        public DateTime? DOB { get; set; }
    }

    public class UpdateStudentDto
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Phone]
        [StringLength(15)]
        public string? Phone { get; set; }

        public DateTime? DOB { get; set; }
    }

    public class StudentResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public DateTime? DOB { get; set; }
        public int EnrollmentCount { get; set; }
    }

    // ─── Course DTOs ────────────────────────────────────────────────────────────

    public class CreateCourseDto
    {
        [Required(ErrorMessage = "Course name is required")]
        [StringLength(150, MinimumLength = 2)]
        public string CourseName { get; set; } = string.Empty;

        [Range(1, 60, ErrorMessage = "Duration must be 1–60 months")]
        public int Duration { get; set; }

        [Range(1, 1000000, ErrorMessage = "Fees must be > 0")]
        public decimal Fees { get; set; }
    }

    public class UpdateCourseDto
    {
        [Required(ErrorMessage = "Course name is required")]
        [StringLength(150, MinimumLength = 2)]
        public string CourseName { get; set; } = string.Empty;

        [Range(1, 60)]
        public int Duration { get; set; }

        [Range(1, 1000000)]
        public decimal Fees { get; set; }
    }

    public class CourseResponseDto
    {
        public int Id { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public int Duration { get; set; }
        public decimal Fees { get; set; }
        public int EnrollmentCount { get; set; }
    }

    // ─── Enrollment DTOs ────────────────────────────────────────────────────────

    public class CreateEnrollmentDto
    {
        [Required]
        public int StudentId { get; set; }

        [Required]
        public int CourseId { get; set; }
    }

    public class EnrollmentResponseDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public int CourseId { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public DateTime EnrolledOn { get; set; }
    }

    // ─── Generic API Response ───────────────────────────────────────────────────

    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }

        public static ApiResponse<T> Ok(T data, string message = "Success") =>
            new() { Success = true, Message = message, Data = data };

        public static ApiResponse<T> Fail(string message) =>
            new() { Success = false, Message = message, Data = default };
    }

    public class ApiResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;

        public static ApiResponse Ok(string message = "Success") =>
            new() { Success = true, Message = message };

        public static ApiResponse Fail(string message) =>
            new() { Success = false, Message = message };
    }
}
