using CollegeERP.Domain.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeERP.Application.Interfaces.Repositories
{
    public interface ISemesterRepository
    {
        Task<Semester> CreateAsync(Semester semester);

        Task<Semester?> GetByIdAsync(int semesterId);

        Task<IEnumerable<Semester>> GetByCourseIdAsync(int courseId);

        Task<IEnumerable<Semester>> GetAllAsync();

        Task UpdateAsync(Semester semester);
    }
}
