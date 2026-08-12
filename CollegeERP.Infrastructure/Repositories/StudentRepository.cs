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

        public async Task<Student> CreateAsync(Student student)
        {
            await _context.Students.AddAsync(student);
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
            return await _context.Students.FirstOrDefaultAsync(s => s.StudentId == studentId);
        }

        public async Task<IEnumerable<Student>> GetAllAsync()
        {
            return await _context.Students.ToListAsync();
        }

        public async Task<Student> UpdateAsync(Student student)
        {
            _context.Students.Update(student);
            try
            {
            await _context.SaveChangesAsync();
            }
            catch(DbUpdateException ex) when (DbExceptionHelper.IsForeignKeyViolation(ex))
            {
                throw new InvalidOperationException("cant delete a student if user still exists.", ex);
            }

            return student;
        }

       
    }
}
