using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeERP.Application.DTOs.Student
{
    public class GetStudentResponse
    {


        public int StudentId { get; set; }
        public string Name { get; set; } = null!;
        public string EnrollmentNo { get; set; } = null!;
        public int CourseId { get; set; }


        public int UserId { get; set; }
        public string Email { get; set; } = null!;


        public string FatherName { get; set; } = null!;
        public DateOnly DateOfBirth { get; set; }
        public string PhoneNumber { get; set; } = null!;
        public string? Address { get; set; }
        public string? LastQualification { get; set; }


    }
}
