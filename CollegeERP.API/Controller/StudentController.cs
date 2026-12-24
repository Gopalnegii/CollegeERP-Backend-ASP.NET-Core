using CollegeERP.Application.DTOs.Student;
using CollegeERP.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CollegeERP.API.Controller
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _studentService.GetAllAsync());
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetMe()
        {
            var claimId = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claimId == null)
            {
                throw new UnauthorizedAccessException("Invalid Token");
            }

            return Ok(await _studentService.GetByUserIdAsync(int.Parse(claimId.Value)));
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _studentService.GetByIdAsync(id));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateStudentRequest request)
        {
            var createdStudent = await _studentService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = createdStudent.StudentId }, createdStudent);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateStudentRequest request)
        {
            var updatedStudent = await _studentService.UpdateAsync(id, request);
            return Ok(updatedStudent);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _studentService.DeleteAsync(id);
            return NoContent();
        }
    }
}
