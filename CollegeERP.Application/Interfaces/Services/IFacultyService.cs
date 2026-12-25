using CollegeERP.Application.DTOs.Faculty;
using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeERP.Application.Interfaces.Services
{
    public interface IFacultyService
    {
        Task<GetFacultyResponse> CreateAsync(CreateFacultyRequest request);

        Task<GetFacultyResponse> GetByIdAsync(int facultyId);

        Task<GetFacultyResponse> GetByUserIdAsync(int userId);

        Task<IEnumerable<GetFacultyResponse>> GetAllAsync();

        Task<GetFacultyResponse> UpdateAsync(int facultyId, UpdateFacultyRequest request);

        Task DeleteAsync(int facultyId);
    }
}
