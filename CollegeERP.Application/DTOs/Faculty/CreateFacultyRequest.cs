using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CollegeERP.Application.DTOs.Faculty
{
    public class CreateFacultyRequest
    {
        [Required]
        [StringLength(20)]
        public string FacultyCode { get; set; } = null!;

        [Required]
        public int DepartmentId { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(50)]
        public string Email { get; set; } = null!;

        [Required]
        [MinLength(8, ErrorMessage = "Minimum 8 Characters required")]
        public string Password { get; set; } = null!;
    }
}
