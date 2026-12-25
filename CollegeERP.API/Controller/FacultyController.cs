using CollegeERP.Application.DTOs.Faculty;
using CollegeERP.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CollegeERP.API.Controller
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class FacultyController : ControllerBase
    {
        private readonly IFacultyService _facultyService;

        public FacultyController(IFacultyService facultyService)
        {
            _facultyService = facultyService;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _facultyService.GetAllAsync());
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetMe()
        {
            var claimId = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claimId == null)
            {
                throw new UnauthorizedAccessException("Invalid Token");
            }

            return Ok(await _facultyService.GetByUserIdAsync(int.Parse(claimId.Value)));
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _facultyService.GetByIdAsync(id));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateFacultyRequest request)
        {
            var createdFaculty = await _facultyService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = createdFaculty.FacultyId }, createdFaculty);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateFacultyRequest request)
        {
            var updatedFaculty = await _facultyService.UpdateAsync(id, request);
            return Ok(updatedFaculty);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _facultyService.DeleteAsync(id);
            return NoContent();
        }
    }
}
