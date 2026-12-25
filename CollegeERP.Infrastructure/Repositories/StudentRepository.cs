using CollegeERP.Application.Interfaces.Repositories;
using CollegeERP.Domain.Data.Entities;
using CollegeERP.Domain.Exceptions;
using CollegeERP.Infrastructure.Data.Context;
using CollegeERP.Infrastructure.Helpers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeERP.Infrastructure.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly CollegeERPDbContext _context;

        public StudentRepository(CollegeERPDbContext context)
        {
            _context = context;
        }

        public async Task<Student> CreateAsync(Student student, User user, StudentProfile studentProfile)
        {
            await _context.Users.AddAsync(user);
            await _context.Students.AddAsync(student);
            await _context.StudentProfiles.AddAsync(studentProfile);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (DbExceptionHelper.IsUniqueConstraintViolation(ex))
            {
                throw new AlreadyExistsException($"A student with enrollment number '{student.EnrollmentNo}' or email '{user.Email}' already exists.");
            }
            return student;
        }

        public async Task<Student?> GetByIdAsync(int studentId)
        {
            return await _context.Students
                .Include(s => s.User)
                .Include(s => s.StudentProfile)
                .FirstOrDefaultAsync(s => s.StudentId == studentId && s.Status != 0);
        }

        public async Task<Student?> GetByUserIdAsync(int userId)
        {
            return await _context.Students
                .Include(s => s.User)
                .Include(s => s.StudentProfile)
                .FirstOrDefaultAsync(s => s.UserId == userId && s.Status != 0);
        }

        public async Task<IEnumerable<Student>> GetAllAsync()
        {
            return await _context.Students
                .Include(s => s.User)
                .Include(s => s.StudentProfile)
                .Where(s => s.Status != 0)
                .ToListAsync();
        }

        public async Task<bool> AnyActiveByCourseAsync(int courseId)
        {
            return await _context.Students.AnyAsync(s => s.CourseId == courseId && s.Status != 0);
        }

        public async Task UpdateAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (DbExceptionHelper.IsUniqueConstraintViolation(ex))
            {
                throw new AlreadyExistsException("A user with this email or enrollment number already exists.");
            }
        }
    }
}
