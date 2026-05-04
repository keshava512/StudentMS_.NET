using Microsoft.AspNetCore.Mvc;
using StudentMS.DTOs;
using StudentMS.Services;

namespace StudentMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _service;

        public CoursesController(ICourseService service) => _service = service;

        // ── GET api/courses ──────────────────────────────────────────────────────
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<CourseResponseDto>>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var courses = await _service.GetAllAsync();
            return Ok(ApiResponse<List<CourseResponseDto>>.Ok(courses, $"{courses.Count} course(s) found."));
        }

        // ── GET api/courses/5 ────────────────────────────────────────────────────
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<CourseResponseDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 404)]
        public async Task<IActionResult> GetById(int id)
        {
            var course = await _service.GetByIdAsync(id);
            if (course is null)
                return NotFound(ApiResponse.Fail($"Course with ID {id} not found."));

            return Ok(ApiResponse<CourseResponseDto>.Ok(course));
        }

        // ── POST api/courses ─────────────────────────────────────────────────────
        // ModelState validation is automatic — Program.cs configures InvalidModelStateResponseFactory.
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<CourseResponseDto>), 201)]
        [ProducesResponseType(typeof(ApiResponse), 400)]
        public async Task<IActionResult> Create([FromBody] CreateCourseDto dto)
        {
            var (success, message, data) = await _service.CreateAsync(dto);
            if (!success)
                return BadRequest(ApiResponse.Fail(message));

            return CreatedAtAction(nameof(GetById), new { id = data!.Id },
                ApiResponse<CourseResponseDto>.Ok(data, message));
        }

        // ── PUT api/courses/5 ────────────────────────────────────────────────────
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse), 200)]
        [ProducesResponseType(typeof(ApiResponse), 400)]
        [ProducesResponseType(typeof(ApiResponse), 404)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCourseDto dto)
        {
            var (success, message) = await _service.UpdateAsync(id, dto);
            if (!success)
            {
                if (message.Contains("not found", StringComparison.OrdinalIgnoreCase))
                    return NotFound(ApiResponse.Fail(message));

                return BadRequest(ApiResponse.Fail(message));
            }

            return Ok(ApiResponse.Ok(message));
        }

        // ── DELETE api/courses/5 ─────────────────────────────────────────────────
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
