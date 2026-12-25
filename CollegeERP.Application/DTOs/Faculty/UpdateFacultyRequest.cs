using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CollegeERP.Application.DTOs.Faculty
{
    public class UpdateFacultyRequest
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
    }
}
