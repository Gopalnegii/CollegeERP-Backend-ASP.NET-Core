using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CollegeERP.Application.DTOs.Semester
{
    public class UpdateSemesterRequest
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int CourseId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int SemesterNo { get; set; }
    }
}
