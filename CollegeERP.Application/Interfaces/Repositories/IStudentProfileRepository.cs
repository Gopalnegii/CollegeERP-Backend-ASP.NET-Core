using CollegeERP.Domain.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeERP.Application.Interfaces.Repositories
{
    public interface IStudentProfileRepository
    {
        Task<StudentProfile> CreateAsync(StudentProfile studentProfile);
        Task<StudentProfile?> GetByIdAsync(int studentId);
        Task<StudentProfile> UpdateAsync(StudentProfile studentProfile);
    }
}
