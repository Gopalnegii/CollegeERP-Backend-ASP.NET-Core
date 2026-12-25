using CollegeERP.Application.DTOs.Faculty;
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
    public class FacultyService : IFacultyService
    {
        private readonly IFacultyRepository _facultyRepository;
        private readonly IUserRepository _userRepository;
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IPasswordHashingService _passwordHashingService;

        public FacultyService(
            IFacultyRepository facultyRepository,
            IUserRepository userRepository,
            IDepartmentRepository departmentRepository,
            IRoleRepository roleRepository,
            IPasswordHashingService passwordHashingService)
        {
            _facultyRepository = facultyRepository;
            _userRepository = userRepository;
            _departmentRepository = departmentRepository;
            _roleRepository = roleRepository;
            _passwordHashingService = passwordHashingService;
        }

        public async Task<GetFacultyResponse> CreateAsync(CreateFacultyRequest request)
        {
            var findUser = await _userRepository.GetByEmailAsync(request.Email);
            if (findUser != null)
            {
                throw new AlreadyExistsException($"A user with email '{findUser.Email}' already exists.");
            }

            var department = await _departmentRepository.GetDepartmentByIdAsync(request.DepartmentId);
            if (department == null)
            {
                throw new KeyNotFoundException("Department not found.");
            }

            var facultyRole = await _roleRepository.GetByNameAsync(RoleNames.Faculty);
            if (facultyRole == null)
            {
                throw new InvalidOperationException("Faculty role is not configured.");
            }

            var user = new User
            {
                Email = request.Email,
                RoleId = facultyRole.RoleId,
                Status = 1
            };
            user.PasswordHash = _passwordHashingService.HashPassword(user, request.Password);

            var faculty = new Faculty
            {
                FacultyCode = request.FacultyCode,
                DepartmentId = request.DepartmentId,
                Status = 1,
                User = user
            };

            await _facultyRepository.CreateAsync(faculty, user);

            return MapToResponse(faculty);
        }

        public async Task<GetFacultyResponse> GetByIdAsync(int facultyId)
        {
            var faculty = await _facultyRepository.GetByIdAsync(facultyId);
            if (faculty == null)
            {
                throw new KeyNotFoundException("Faculty not found.");
            }

            return MapToResponse(faculty);
        }

        public async Task<GetFacultyResponse> GetByUserIdAsync(int userId)
        {
            var faculty = await _facultyRepository.GetByUserIdAsync(userId);
            if (faculty == null)
            {
                throw new KeyNotFoundException("Faculty not found.");
            }

            return MapToResponse(faculty);
        }

        public async Task<IEnumerable<GetFacultyResponse>> GetAllAsync()
        {
            var faculties = await _facultyRepository.GetAllAsync();
            return faculties.Select(MapToResponse);
        }

        public async Task<GetFacultyResponse> UpdateAsync(int facultyId, UpdateFacultyRequest request)
        {
            var faculty = await _facultyRepository.GetByIdAsync(facultyId);
            if (faculty == null)
            {
                throw new KeyNotFoundException("Faculty not found.");
            }

            var department = await _departmentRepository.GetDepartmentByIdAsync(request.DepartmentId);
            if (department == null)
            {
                throw new KeyNotFoundException("Department not found.");
            }

            if (!string.Equals(faculty.User.Email, request.Email, StringComparison.OrdinalIgnoreCase))
            {
                var existingUser = await _userRepository.GetByEmailAsync(request.Email);
                if (existingUser != null && existingUser.UserId != faculty.UserId)
                {
                    throw new AlreadyExistsException($"A user with email '{request.Email}' already exists.");
                }
            }

            faculty.FacultyCode = request.FacultyCode;
            faculty.DepartmentId = request.DepartmentId;
            faculty.User.Email = request.Email;

            await _facultyRepository.UpdateAsync();

            return MapToResponse(faculty);
        }

        public async Task DeleteAsync(int facultyId)
        {
            var faculty = await _facultyRepository.GetByIdAsync(facultyId);
            if (faculty == null)
            {
                throw new KeyNotFoundException("Faculty not found.");
            }

            faculty.Status = 0;
            faculty.User.Status = 0;

            await _facultyRepository.UpdateAsync();
        }

        private static GetFacultyResponse MapToResponse(Faculty faculty)
        {
            return new GetFacultyResponse
            {
                FacultyId = faculty.FacultyId,
                FacultyCode = faculty.FacultyCode,
                DepartmentId = faculty.DepartmentId,
                UserId = faculty.UserId,
                Email = faculty.User.Email
            };
        }
    }
}
