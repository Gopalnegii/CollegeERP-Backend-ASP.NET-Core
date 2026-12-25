using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeERP.Application.DTOs.Faculty
{
    public class GetFacultyResponse
    {
        public int FacultyId { get; set; }
        public string FacultyCode { get; set; } = null!;
        public int DepartmentId { get; set; }
        public int UserId { get; set; }
        public string Email { get; set; } = null!;
    }
}
