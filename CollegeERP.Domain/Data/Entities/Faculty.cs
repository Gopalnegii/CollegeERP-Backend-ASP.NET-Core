using System;
using System.Collections.Generic;

namespace CollegeERP.Domain.Data.Entities;

public partial class Faculty
{
    public int FacultyId { get; set; }

    public string FacultyCode { get; set; } = null!;

    public int DepartmentId { get; set; }

    public int UserId { get; set; }

    public byte Status { get; set; }

    public virtual Department Department { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
