using Microsoft.AspNetCore.Mvc;
using StudentMS.DTOs;
using StudentMS.Services;

namespace StudentMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentService _service;

        public EnrollmentsController(IEnrollmentService service) => _service = service;

        // ── GET api/enrollments ──────────────────────────────────────────────────
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<EnrollmentResponseDto>>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var list = await _service.GetAllAsync();
            return Ok(ApiResponse<List<EnrollmentResponseDto>>.Ok(list, $"{list.Count} enrollment(s) found."));
        }

        // ── GET api/enrollments/student/3 ────────────────────────────────────────
        [HttpGet("student/{studentId:int}")]
        [ProducesResponseType(typeof(ApiResponse<List<EnrollmentResponseDto>>), 200)]
        public async Task<IActionResult> GetByStudent(int studentId)
        {
            var list = await _service.GetByStudentAsync(studentId);
            return Ok(ApiResponse<List<EnrollmentResponseDto>>.Ok(list, $"{list.Count} enrollment(s) found."));
        }

        // ── GET api/enrollments/course/2 ─────────────────────────────────────────
        [HttpGet("course/{courseId:int}")]
        [ProducesResponseType(typeof(ApiResponse<List<EnrollmentResponseDto>>), 200)]
        public async Task<IActionResult> GetByCourse(int courseId)
        {
            var list = await _service.GetByCourseAsync(courseId);
            return Ok(ApiResponse<List<EnrollmentResponseDto>>.Ok(list, $"{list.Count} enrollment(s) found."));
        }

        // ── POST api/enrollments ─────────────────────────────────────────────────
        // ModelState validation automatic — Program.cs handles the 400 shape.
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<EnrollmentResponseDto>), 201)]
        [ProducesResponseType(typeof(ApiResponse), 400)]
        public async Task<IActionResult> Create([FromBody] CreateEnrollmentDto dto)
        {
            var (success, message, data) = await _service.CreateAsync(dto);
            if (!success)
                return BadRequest(ApiResponse.Fail(message));

            return StatusCode(201, ApiResponse<EnrollmentResponseDto>.Ok(data!, message));
        }

        // ── DELETE api/enrollments/5 ─────────────────────────────────────────────
        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse), 200)]
        [ProducesResponseType(typeof(ApiResponse), 404)]
        public async Task<IActionResult> Delete(int id)
        {
            var (success, message) = await _service.DeleteAsync(id);
            if (!success)
                return NotFound(ApiResponse.Fail(message));

            return Ok(ApiResponse.Ok(message));
        }
    }
}
