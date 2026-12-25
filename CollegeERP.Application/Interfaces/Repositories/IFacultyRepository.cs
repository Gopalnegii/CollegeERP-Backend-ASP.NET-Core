using CollegeERP.Domain.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeERP.Application.Interfaces.Repositories
{
    public interface IFacultyRepository
    {
        Task<Faculty> CreateAsync(Faculty faculty, User user);

        Task<Faculty?> GetByIdAsync(int facultyId);

        Task<Faculty?> GetByUserIdAsync(int userId);

        Task<IEnumerable<Faculty>> GetAllAsync();

        Task<bool> AnyActiveByDepartmentAsync(int departmentId);

        Task UpdateAsync();
    }
}
