using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeERP.Application.DTOs.Semester
{
    public class GetSemesterResponse
    {
        public int SemesterId { get; set; }
        public int CourseId { get; set; }
        public int SemesterNo { get; set; }
    }
}
