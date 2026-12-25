using CollegeERP.Domain.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeERP.Application.Interfaces.Repositories
{
    public interface IStudentProfileRepository
    {
        Task<IEnumerable<StudentProfile>> GetAllAsync();

        Task<StudentProfile?> GetByIdAsync(int studentId);

        Task<StudentProfile> CreateAsync(StudentProfile studentProfile);

        Task UpdateAsync(StudentProfile studentProfile);
    }
}
