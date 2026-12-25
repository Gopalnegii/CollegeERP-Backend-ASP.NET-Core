using CollegeERP.Application.DTOs.Semester;
using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeERP.Application.Interfaces.Services
{
    public interface ISemesterService
    {
        Task<GetSemesterResponse> CreateAsync(CreateSemesterRequest request);

        Task<GetSemesterResponse> GetByIdAsync(int semesterId);

        Task<IEnumerable<GetSemesterResponse>> GetByCourseIdAsync(int courseId);

        Task<IEnumerable<GetSemesterResponse>> GetAllAsync();

        Task<GetSemesterResponse> UpdateAsync(int semesterId, UpdateSemesterRequest request);

        Task DeleteAsync(int semesterId);
    }
}
