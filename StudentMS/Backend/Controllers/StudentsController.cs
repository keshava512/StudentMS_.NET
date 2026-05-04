using Microsoft.AspNetCore.Mvc;
using StudentMS.DTOs;
using StudentMS.Services;

namespace StudentMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _service;

        public StudentsController(IStudentService service) => _service = service;

        // ── GET api/students ─────────────────────────────────────────────────────
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<StudentResponseDto>>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var students = await _service.GetAllAsync();
            return Ok(ApiResponse<List<StudentResponseDto>>.Ok(students, $"{students.Count} student(s) found."));
        }

        // ── GET api/students/5 ───────────────────────────────────────────────────
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<StudentResponseDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 404)]
        public async Task<IActionResult> GetById(int id)
        {
            var student = await _service.GetByIdAsync(id);
            if (student is null)
                return NotFound(ApiResponse.Fail($"Student with ID {id} not found."));

            return Ok(ApiResponse<StudentResponseDto>.Ok(student));
        }

        // ── POST api/students ────────────────────────────────────────────────────
        // FIX: ModelState validation is now AUTOMATIC (configured in Program.cs).
        //      No need for manual if (!ModelState.IsValid) blocks — they were
        //      removed to avoid code duplication and validation bypass risks.
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<StudentResponseDto>), 201)]
        [ProducesResponseType(typeof(ApiResponse), 400)]
        public async Task<IActionResult> Create([FromBody] CreateStudentDto dto)
        {
            var (success, message, data) = await _service.CreateAsync(dto);
            if (!success)
                return BadRequest(ApiResponse.Fail(message));

            return CreatedAtAction(nameof(GetById), new { id = data!.Id },
                ApiResponse<StudentResponseDto>.Ok(data, message));
        }

        // ── PUT api/students/5 ───────────────────────────────────────────────────
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse), 200)]
        [ProducesResponseType(typeof(ApiResponse), 400)]
        [ProducesResponseType(typeof(ApiResponse), 404)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateStudentDto dto)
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

        // ── DELETE api/students/5 ────────────────────────────────────────────────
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
