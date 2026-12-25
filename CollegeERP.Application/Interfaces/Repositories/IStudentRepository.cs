using CollegeERP.Domain.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeERP.Application.Interfaces.Repositories
{
    public interface IStudentRepository
    {
        Task<Student> CreateAsync(Student student, User user, StudentProfile studentProfile);

        Task<Student?> GetByIdAsync(int studentId);

        Task<Student?> GetByUserIdAsync(int userId);

        Task<IEnumerable<Student>> GetAllAsync();

        Task<bool> AnyActiveByCourseAsync(int courseId);

        Task UpdateAsync();
    }
}
