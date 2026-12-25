using CollegeERP.Application.DTOs.Semester;
using CollegeERP.Application.Interfaces.Repositories;
using CollegeERP.Application.Interfaces.Services;
using CollegeERP.Domain.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CollegeERP.Application.Services
{
    public class SemesterService : ISemesterService
    {
        private readonly ISemesterRepository _semesterRepository;
        private readonly ICourseRepository _courseRepository;

        public SemesterService(ISemesterRepository semesterRepository, ICourseRepository courseRepository)
        {
            _semesterRepository = semesterRepository;
            _courseRepository = courseRepository;
        }

        public async Task<GetSemesterResponse> CreateAsync(CreateSemesterRequest request)
        {
            var course = await _courseRepository.GetCourseByIdAsync(request.CourseId);
            if (course == null)
            {
                throw new KeyNotFoundException("Course not found.");
            }

            if (request.SemesterNo < 1 || request.SemesterNo > course.TotalSemesters)
            {
                throw new ArgumentException($"SemesterNo must be between 1 and {course.TotalSemesters} for course '{course.CourseName}'.");
            }

            var semester = new Semester
            {
                CourseId = request.CourseId,
                SemesterNo = request.SemesterNo,
                Status = 1
            };

            var createdSemester = await _semesterRepository.CreateAsync(semester);

            return MapToResponse(createdSemester);
        }

        public async Task<GetSemesterResponse> GetByIdAsync(int semesterId)
        {
            var semester = await _semesterRepository.GetByIdAsync(semesterId);
            if (semester == null)
            {
                throw new KeyNotFoundException("Semester not found.");
            }

            return MapToResponse(semester);
        }

        public async Task<IEnumerable<GetSemesterResponse>> GetByCourseIdAsync(int courseId)
        {
            var course = await _courseRepository.GetCourseByIdAsync(courseId);
            if (course == null)
            {
                throw new KeyNotFoundException("Course not found.");
            }

            var semesters = await _semesterRepository.GetByCourseIdAsync(courseId);
            return semesters.Select(MapToResponse);
        }

        public async Task<IEnumerable<GetSemesterResponse>> GetAllAsync()
        {
            var semesters = await _semesterRepository.GetAllAsync();
            return semesters.Select(MapToResponse);
        }

        public async Task<GetSemesterResponse> UpdateAsync(int semesterId, UpdateSemesterRequest request)
        {
            var semester = await _semesterRepository.GetByIdAsync(semesterId);
            if (semester == null)
            {
                throw new KeyNotFoundException("Semester not found.");
            }

            var course = await _courseRepository.GetCourseByIdAsync(request.CourseId);
            if (course == null)
            {
                throw new KeyNotFoundException("Course not found.");
            }

            if (request.SemesterNo < 1 || request.SemesterNo > course.TotalSemesters)
            {
                throw new ArgumentException($"SemesterNo must be between 1 and {course.TotalSemesters} for course '{course.CourseName}'.");
            }

            semester.CourseId = request.CourseId;
            semester.SemesterNo = request.SemesterNo;

            await _semesterRepository.UpdateAsync(semester);

            return MapToResponse(semester);
        }

        public async Task DeleteAsync(int semesterId)
        {
            var semester = await _semesterRepository.GetByIdAsync(semesterId);
            if (semester == null)
            {
                throw new KeyNotFoundException("Semester not found.");
            }

            semester.Status = 0;
            await _semesterRepository.UpdateAsync(semester);
        }

        private static GetSemesterResponse MapToResponse(Semester semester)
        {
            return new GetSemesterResponse
            {
                SemesterId = semester.SemesterId,
                CourseId = semester.CourseId,
                SemesterNo = semester.SemesterNo
            };
        }
    }
}
