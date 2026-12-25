using CollegeERP.Domain.Constants;
using CollegeERP.Domain.Data.Entities;
using CollegeERP.Domain.Exceptions;
using CollegeERP.Application.DTOs.User;
using CollegeERP.Application.Interfaces.Repositories;
using CollegeERP.Application.Interfaces.Services;
using Microsoft.AspNetCore.Identity;


namespace CollegeERP.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;
        private readonly IRoleRepository _roleRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IFacultyRepository _facultyRepository;
        private readonly IPasswordHashingService _passwordHashingService;
        private readonly IPasswordHasher<User> _passwordHasher;

        public UserService(
            IUserRepository userRepository,
            IRoleRepository roleRepository,
            IStudentRepository studentRepository,
            IFacultyRepository facultyRepository,
            IPasswordHasher<User> passwordHasher,
            IPasswordHashingService passwordHashingService)
        {
            _repository = userRepository;
            _roleRepository = roleRepository;
            _studentRepository = studentRepository;
            _facultyRepository = facultyRepository;
            _passwordHasher = passwordHasher;
            _passwordHashingService = passwordHashingService;
        }

        public async Task<IEnumerable<UserResponse>> GetAllAsync()
        {
            var users = await _repository.GetAllAsync();
            return users.Select(user => new UserResponse
            {
                UserId = user.UserId,
                Email = user.Email,
                RoleId = user.RoleId
            });
        }

        public async Task<UserResponse> GetByIdAsync(int id)
        {
            var user = await _repository.GetByIdAsync(id);
            if (user == null)
            {
                throw new KeyNotFoundException("User not found.");
            }
            return new UserResponse
            {
                UserId = user.UserId,
                Email = user.Email,
                RoleId = user.RoleId
            };
        }

        public async Task<UserResponse> CreateAsync(CreateUserRequest userInput)
        {
            var role = await _roleRepository.GetByIdAsync(userInput.RoleId);
            if (role == null)
            {
                throw new KeyNotFoundException("Role not found.");
            }
            if (string.Equals(role.RoleName, RoleNames.Student, StringComparison.OrdinalIgnoreCase)
                || string.Equals(role.RoleName, RoleNames.Faculty, StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException($"Use the {role.RoleName} endpoint to create {role.RoleName} accounts.");
            }

            var user = new User
            {
                Email = userInput.Email,
                RoleId = userInput.RoleId
            };
            user.PasswordHash = _passwordHashingService.HashPassword(user, userInput.Password);
            await _repository.AddAsync(user);
            return new UserResponse
            {
                UserId = user.UserId,
                Email = user.Email,
                RoleId = user.RoleId
            };
        }

        public async Task<UserResponse> UpdateAsync(int id, UpdateUserRequest userInput)
        {
            var user = await _repository.GetByIdAsync(id);
            if (user == null)
            {
                throw new KeyNotFoundException("User not found.");
            }

            var targetRole = await _roleRepository.GetByIdAsync(userInput.RoleId);
            if (targetRole == null)
            {
                throw new KeyNotFoundException("Role not found.");
            }

            if (user.RoleId != userInput.RoleId)
            {
                if (await _studentRepository.GetByUserIdAsync(id) != null
                    || await _facultyRepository.GetByUserIdAsync(id) != null)
                {
                    throw new ConflictException("Cannot change role for a user linked to an active Student or Faculty record.");
                }

                if (string.Equals(targetRole.RoleName, RoleNames.Student, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(targetRole.RoleName, RoleNames.Faculty, StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException($"Cannot assign '{targetRole.RoleName}' role directly. Use the {targetRole.RoleName} endpoint.");
                }

                var currentRole = await _roleRepository.GetByIdAsync(user.RoleId);
                if (currentRole != null
                    && string.Equals(currentRole.RoleName, RoleNames.Admin, StringComparison.OrdinalIgnoreCase)
                    && await _repository.CountActiveByRoleAsync(user.RoleId) <= 1)
                {
                    throw new ConflictException("Cannot change the role of the last active Admin.");
                }
            }

            user.Email = userInput.Email;
            user.RoleId = userInput.RoleId;
            await _repository.UpdateAsync(user);
            return new UserResponse
            {
                UserId = user.UserId,
                Email = user.Email,
                RoleId = user.RoleId
            };
        }

        public async Task<UserResponse> UpdateMyProfileAsync(int userId, UpdateMyProfileRequest request)
        {
            var user = await _repository.GetByIdAsync(userId);
            if (user == null)
            {
                throw new KeyNotFoundException("User not found.");
            }

            var isValid = _passwordHashingService.VerifyPassword(user, user.PasswordHash, request.CurrentPassword);
            if (!isValid)
            {
                throw new UnauthorizedAccessException("Current password is incorrect.");
            }

            user.Email = request.Email;
            await _repository.UpdateAsync(user);
            return new UserResponse
            {
                UserId = user.UserId,
                Email = user.Email,
                RoleId = user.RoleId
            };
        }

        public async Task DeleteAsync(int id, int? currentAdminUserId = null)
        {
            if (currentAdminUserId.HasValue && id == currentAdminUserId.Value)
            {
                throw new ConflictException("You cannot delete your own account.");
            }

            var user = await _repository.GetByIdAsync(id);
            if (user == null)
            {
                throw new KeyNotFoundException($"User with id {id} not found.");
            }

            if (await _studentRepository.GetByUserIdAsync(id) != null
                || await _facultyRepository.GetByUserIdAsync(id) != null)
            {
                throw new ConflictException("Cannot delete a user linked to an active Student or Faculty record. Delete them through the Student or Faculty endpoint.");
            }

            var currentRole = await _roleRepository.GetByIdAsync(user.RoleId);
            if (currentRole != null
                && string.Equals(currentRole.RoleName, RoleNames.Admin, StringComparison.OrdinalIgnoreCase)
                && await _repository.CountActiveByRoleAsync(user.RoleId) <= 1)
            {
                throw new ConflictException("Cannot delete the last active Admin.");
            }

            user.Status = 0;
            await _repository.UpdateAsync(user);
        }

        public async Task ChangePasswordAsync(int id, ChangePasswordRequest passwards)
        {
            var user = await _repository.GetByIdAsync(id);
            if (user == null)
            {
                throw new KeyNotFoundException($"User with id {id} not found.");
            }
            var verificationResult = _passwordHashingService.VerifyPassword(user, user.PasswordHash, passwards.CurrentPassword);
            if (verificationResult == false)
            {
                throw new UnauthorizedAccessException("Current password is incorrect.");
            }
            user.PasswordHash = _passwordHasher.HashPassword(user, passwards.NewPassword);
            await _repository.UpdateAsync(user);
        }
    }
}
