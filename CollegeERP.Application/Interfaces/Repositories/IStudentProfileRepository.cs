using CollegeERP.Domain.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeERP.Application.Interfaces.Repositories
{
    public interface IStudentProfileRepository
    {
        Task<StudentProfile?> GetByIdAsync(int studentId);
    }
}
