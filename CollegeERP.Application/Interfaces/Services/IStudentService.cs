using CollegeERP.Application.DTOs.Student;
using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeERP.Application.Interfaces.Services
{
    public interface IStudentService
    {
        Task<GetStudentResponse> CreateAsync(CreateStudentRequest request);

        Task<GetStudentResponse> GetByIdAsync(int studentId);

        Task<GetStudentResponse> GetByUserIdAsync(int userId);

        Task<IEnumerable<GetStudentResponse>> GetAllAsync();

        Task<GetStudentResponse> UpdateAsync(int studentId, UpdateStudentRequest request);

        Task DeleteAsync(int studentId);
    }
}
