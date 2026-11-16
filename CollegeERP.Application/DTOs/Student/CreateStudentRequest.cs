using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CollegeERP.Application.DTOs.Student
{
    public class CreateStudentRequest
    {

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = null!;
        [Required]
        [StringLength(20)]
        public string EnrollmentNo { get; set; } = null!;

        [Required]
        public int CourseId { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        [MinLength(8, ErrorMessage = "Minimum 8 Characters required")]
        public string Password { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string FatherName { get; set; } = null!;

        [Required]
        public DateOnly DateOfBirth { get; set; }

        [Required]
        [Phone]
        public string PhoneNumber { get; set; } = null!;

        [StringLength(200)]
        public string? Address { get; set; }

        [StringLength(100)]
        public string? LastQualification { get; set; }

    }

}
