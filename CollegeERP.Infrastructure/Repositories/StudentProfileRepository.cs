using CollegeERP.Application.Interfaces.Repositories;
using CollegeERP.Domain.Data.Entities;
using CollegeERP.Domain.Exceptions;
using CollegeERP.Infrastructure.Data.Context;
using CollegeERP.Infrastructure.Helpers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CollegeERP.Infrastructure.Repositories
{
    public class StudentProfileRepository : IStudentProfileRepository
    {
        private readonly CollegeERPDbContext _context;

        public StudentProfileRepository(CollegeERPDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<StudentProfile>> GetAllAsync()
        {
            return await _context.StudentProfiles
                .Where(sp => sp.Status != 0)
                .ToListAsync();
        }

        public async Task<StudentProfile?> GetByIdAsync(int studentId)
        {
            return await _context.StudentProfiles
                .FirstOrDefaultAsync(sp => sp.StudentId == studentId && sp.Status != 0);
        }

        public async Task<StudentProfile> CreateAsync(StudentProfile studentProfile)
        {
            await _context.StudentProfiles.AddAsync(studentProfile);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (DbExceptionHelper.IsUniqueConstraintViolation(ex))
            {
                throw new AlreadyExistsException($"A profile for student with id {studentProfile.StudentId} already exists.");
            }
            catch (DbUpdateException ex) when (DbExceptionHelper.IsForeignKeyViolation(ex))
            {
                throw new KeyNotFoundException($"Student with id {studentProfile.StudentId} not found.");
            }
            return studentProfile;
        }

        public async Task UpdateAsync(StudentProfile studentProfile)
        {
            _context.StudentProfiles.Update(studentProfile);
            await _context.SaveChangesAsync();
        }
    }
}
