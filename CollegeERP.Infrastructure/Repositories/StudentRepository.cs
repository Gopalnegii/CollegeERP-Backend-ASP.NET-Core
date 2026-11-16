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
                throw new AlreadyExistsException($"A student with the enrollment number {student.EnrollmentNo} already exists.");
            }
            return student;
        }

        public async Task<Student?> GetByIdAsync(int studentId)
        {
            return await _context.Students.FirstOrDefaultAsync(s => s.StudentId == studentId && s.Status==1);
        }

        public async Task<IEnumerable<Student>> GetAllAsync()
        {
            return await _context.Students.Where(s => s.Status == 1).ToListAsync();
        }

        public async Task UpdateAsync()
        {
            await _context.SaveChangesAsync();
            
        }

       
    }
}
