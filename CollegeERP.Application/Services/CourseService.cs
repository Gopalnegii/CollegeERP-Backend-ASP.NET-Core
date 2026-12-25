using CollegeERP.Domain.Data.Entities;
using CollegeERP.Domain.Exceptions;
using CollegeERP.Application.DTOs.Courses;
using CollegeERP.Application.Interfaces.Repositories;
using CollegeERP.Application.Interfaces.Services;

namespace CollegeERP.Application.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _courseRepository;
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly ISemesterRepository _semesterRepository;

        public CourseService(
            ICourseRepository courseRepository,
            IDepartmentRepository departmentRepository,
            IStudentRepository studentRepository,
            ISemesterRepository semesterRepository)
        {
            _courseRepository = courseRepository;
            _departmentRepository = departmentRepository;
            _studentRepository = studentRepository;
            _semesterRepository = semesterRepository;
        }
        public async Task<GetCourseResponse> GetCourseAsync(int id)
        {
             var repoResponse = await _courseRepository.GetCourseByIdAsync(id);
            if (repoResponse == null)
            {
                throw new KeyNotFoundException("Course Not Found");
            }
            var Course = new GetCourseResponse {
                CourseId = repoResponse.CourseId,
                CourseName = repoResponse.CourseName,
                DepartmentId = repoResponse.DepartmentId,
                TotalSemesters = repoResponse.TotalSemesters,
            };
            return Course;
        }
        public async Task<IEnumerable<GetCourseResponse>> GetAllCoursesAsync()
        {
            var courses = await _courseRepository.GetAllCourseAsync();
            return courses.Select(c=> new GetCourseResponse {
                CourseId = c.CourseId,
                DepartmentId= c.DepartmentId,
                CourseName=c.CourseName,
                TotalSemesters = c.TotalSemesters
            });
        }
        public async Task DeleteCourseAsync(int id)
        {
            var course = await _courseRepository.GetCourseByIdAsync(id);
            if (course == null)
            {
                throw new KeyNotFoundException("Course not Found");
            }
            if (await _studentRepository.AnyActiveByCourseAsync(id))
            {
                throw new ConflictException("Cannot delete course because active students are enrolled in it.");
            }
            if ((await _semesterRepository.GetByCourseIdAsync(id)).Any())
            {
                throw new ConflictException("Cannot delete course because active semesters exist for it.");
            }
            course.Status = 0;
            await _courseRepository.UpdateCourseAsync(course);
        }

        public async Task<GetCourseResponse> UpdateCourseAsync(int id, UpdateCourseRequest request)
        {
            var course = await _courseRepository.GetCourseByIdAsync(id);
            if (course == null)
            {
                throw new KeyNotFoundException("Course not found.");
            }
            var department = await _departmentRepository.GetDepartmentByIdAsync(request.DepartmentId);
            if (department == null)
            {
                throw new KeyNotFoundException("Department not found.");
            }
            var activeSemesters = await _semesterRepository.GetByCourseIdAsync(id);
            if (activeSemesters.Any(s => s.SemesterNo > request.TotalSemesters))
            {
                throw new ConflictException("TotalSemesters cannot be less than an existing active semester number.");
            }
            course.TotalSemesters = request.TotalSemesters;
            course.CourseName = request.CourseName;
            course.DepartmentId = request.DepartmentId;
            await _courseRepository.UpdateCourseAsync(course);
            return new GetCourseResponse
            {
                CourseId = course.CourseId,
                DepartmentId = course.DepartmentId,
                CourseName = course.CourseName,
                TotalSemesters = course.TotalSemesters
            };
        }
        public async Task<GetCourseResponse> CreateCourseAsync(CreateCourseRequest request)
        {
            var department = await _departmentRepository.GetDepartmentByIdAsync(request.DepartmentId);
            if (department == null)
            {
                throw new KeyNotFoundException("Department not found.");
            }
            var serviceRequest = new Course
            {
                TotalSemesters= request.TotalSemesters,
                DepartmentId= request.DepartmentId,
                CourseName= request.CourseName,
            };
            var repositoryResponse = await _courseRepository.CreateCourseAsync(serviceRequest);
            var serviceResponse = new GetCourseResponse
            {
                CourseId= repositoryResponse.CourseId,
                CourseName= repositoryResponse.CourseName,
                DepartmentId= repositoryResponse.DepartmentId,
                TotalSemesters= repositoryResponse.TotalSemesters
            };
            return serviceResponse;
        }

    }
}
