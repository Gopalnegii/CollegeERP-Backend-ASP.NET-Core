using CollegeERP.Application.Interfaces.Services;
using CollegeERP.Domain.Data.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeERP.Application.Services
{
    public class PasswordHashingService : IPasswordHashingService
    {
        private readonly IPasswordHasher<User> _passwordHasher;

        public PasswordHashingService(IPasswordHasher<User> passwordHasher)
        {
            _passwordHasher = passwordHasher;
        }

        public string HashPassword(User user, string password)
        {
            return _passwordHasher.HashPassword(user, password);
        }

        public bool VerifyPassword(User user, string hashedPassword, string password)
        {
            return _passwordHasher.VerifyHashedPassword(
                user, hashedPassword, password
            ) != PasswordVerificationResult.Failed;
        }
    }
}
