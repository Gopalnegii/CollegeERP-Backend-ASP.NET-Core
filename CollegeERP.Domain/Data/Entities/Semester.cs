using System;
using System.Collections.Generic;

namespace CollegeERP.Domain.Data.Entities;

public partial class Semester
{
    public int SemesterId { get; set; }

    public int CourseId { get; set; }

    public int SemesterNo { get; set; }

    public byte Status { get; set; }

    public virtual Course Course { get; set; } = null!;
}
