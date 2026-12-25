using CollegeERP.Application.DTOs.Student;
using CollegeERP.Application.Interfaces.Repositories;
using CollegeERP.Application.Interfaces.Services;
using CollegeERP.Domain.Constants;
using CollegeERP.Domain.Data.Entities;
using CollegeERP.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CollegeERP.Application.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IUserRepository _userRepository;
        private readonly ICourseRepository _courseRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IPasswordHashingService _passwordHashingService;

        public StudentService(
            IStudentRepository studentRepository,
            IUserRepository userRepository,
            ICourseRepository courseRepository,
            IRoleRepository roleRepository,
            IPasswordHashingService passwordHashingService)
        {
            _studentRepository = studentRepository;
            _userRepository = userRepository;
            _courseRepository = courseRepository;
            _roleRepository = roleRepository;
            _passwordHashingService = passwordHashingService;
        }

        public async Task<GetStudentResponse> CreateAsync(CreateStudentRequest request)
        {
            var findUser = await _userRepository.GetByEmailAsync(request.Email);
            if (findUser != null)
            {
                throw new AlreadyExistsException($"A user with email '{findUser.Email}' already exists.");
            }

            var course = await _courseRepository.GetCourseByIdAsync(request.CourseId);
            if (course == null)
            {
                throw new KeyNotFoundException("Course not found.");
            }

            var studentRole = await _roleRepository.GetByNameAsync(RoleNames.Student);
            if (studentRole == null)
            {
                throw new InvalidOperationException("Student role is not configured.");
            }

            var user = new User
            {
                Email = request.Email,
                RoleId = studentRole.RoleId,
                Status = 1
            };
            user.PasswordHash = _passwordHashingService.HashPassword(user, request.Password);

            var student = new Student
            {
                Name = request.Name,
                EnrollmentNo = request.EnrollmentNo,
                CourseId = request.CourseId,
                Status = 1,
                User = user
            };

            var profile = new StudentProfile
            {
                FatherName = request.FatherName,
                DateOfBirth = request.DateOfBirth,
                PhoneNumber = request.PhoneNumber,
                Address = request.Address,
                LastQualification = request.LastQualification,
                Status = 1,
                Student = student
            };

            await _studentRepository.CreateAsync(student, user, profile);

            return MapToResponse(student);
        }

        public async Task<GetStudentResponse> GetByIdAsync(int studentId)
        {
            var student = await _studentRepository.GetByIdAsync(studentId);
            if (student == null)
            {
                throw new KeyNotFoundException("Student not found.");
            }

            return MapToResponse(student);
        }

        public async Task<GetStudentResponse> GetByUserIdAsync(int userId)
        {
            var student = await _studentRepository.GetByUserIdAsync(userId);
            if (student == null)
            {
                throw new KeyNotFoundException("Student not found.");
            }

            return MapToResponse(student);
        }

        public async Task<IEnumerable<GetStudentResponse>> GetAllAsync()
        {
            var students = await _studentRepository.GetAllAsync();
            return students.Select(MapToResponse);
        }

        public async Task<GetStudentResponse> UpdateAsync(int studentId, UpdateStudentRequest request)
        {
            var student = await _studentRepository.GetByIdAsync(studentId);
            if (student == null)
            {
                throw new KeyNotFoundException("Student not found.");
            }

            var course = await _courseRepository.GetCourseByIdAsync(request.CourseId);
            if (course == null)
            {
                throw new KeyNotFoundException("Course not found.");
            }

            if (!string.Equals(student.User.Email, request.Email, StringComparison.OrdinalIgnoreCase))
            {
                var existingUser = await _userRepository.GetByEmailAsync(request.Email);
                if (existingUser != null && existingUser.UserId != student.UserId)
                {
                    throw new AlreadyExistsException($"A user with email '{request.Email}' already exists.");
                }
            }

            student.Name = request.Name;
            student.CourseId = request.CourseId;
            student.User.Email = request.Email;

            if (student.StudentProfile != null)
            {
                student.StudentProfile.FatherName = request.FatherName;
                student.StudentProfile.DateOfBirth = request.DateOfBirth;
                student.StudentProfile.PhoneNumber = request.PhoneNumber;
                student.StudentProfile.Address = request.Address;
                student.StudentProfile.LastQualification = request.LastQualification;
            }

            await _studentRepository.UpdateAsync();

            return MapToResponse(student);
        }

        public async Task DeleteAsync(int studentId)
        {
            var student = await _studentRepository.GetByIdAsync(studentId);
            if (student == null)
            {
                throw new KeyNotFoundException("Student not found.");
            }

            student.Status = 0;
            student.User.Status = 0;
            if (student.StudentProfile != null)
            {
                student.StudentProfile.Status = 0;
            }

            await _studentRepository.UpdateAsync();
        }

        private static GetStudentResponse MapToResponse(Student student)
        {
            return new GetStudentResponse
            {
                StudentId = student.StudentId,
                Name = student.Name,
                EnrollmentNo = student.EnrollmentNo,
                CourseId = student.CourseId,
                UserId = student.UserId,
                Email = student.User.Email,
                FatherName = student.StudentProfile?.FatherName ?? string.Empty,
                DateOfBirth = student.StudentProfile?.DateOfBirth ?? default,
                PhoneNumber = student.StudentProfile?.PhoneNumber ?? string.Empty,
                Address = student.StudentProfile?.Address,
                LastQualification = student.StudentProfile?.LastQualification
            };
        }
    }
}
