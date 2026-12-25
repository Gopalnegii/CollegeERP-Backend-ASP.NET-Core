using CollegeERP.Application.DTOs.Semester;
using CollegeERP.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CollegeERP.API.Controller
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class SemesterController : ControllerBase
    {
        private readonly ISemesterService _semesterService;

        public SemesterController(ISemesterService semesterService)
        {
            _semesterService = semesterService;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _semesterService.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _semesterService.GetByIdAsync(id));
        }

        [HttpGet("course/{courseId}")]
        public async Task<IActionResult> GetByCourseId(int courseId)
        {
            return Ok(await _semesterService.GetByCourseIdAsync(courseId));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateSemesterRequest request)
        {
            var createdSemester = await _semesterService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = createdSemester.SemesterId }, createdSemester);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateSemesterRequest request)
        {
            var updatedSemester = await _semesterService.UpdateAsync(id, request);
            return Ok(updatedSemester);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _semesterService.DeleteAsync(id);
            return NoContent();
        }
    }
}
