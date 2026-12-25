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
    public class FacultyRepository : IFacultyRepository
    {
        private readonly CollegeERPDbContext _context;

        public FacultyRepository(CollegeERPDbContext context)
        {
            _context = context;
        }

        public async Task<Faculty> CreateAsync(Faculty faculty, User user)
        {
            await _context.Users.AddAsync(user);
            await _context.Faculties.AddAsync(faculty);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (DbExceptionHelper.IsUniqueConstraintViolation(ex))
            {
                throw new AlreadyExistsException($"A faculty with code '{faculty.FacultyCode}' or email '{user.Email}' already exists.");
            }
            return faculty;
        }

        public async Task<Faculty?> GetByIdAsync(int facultyId)
        {
            return await _context.Faculties
                .Include(f => f.User)
                .FirstOrDefaultAsync(f => f.FacultyId == facultyId && f.Status != 0);
        }

        public async Task<Faculty?> GetByUserIdAsync(int userId)
        {
            return await _context.Faculties
                .Include(f => f.User)
                .FirstOrDefaultAsync(f => f.UserId == userId && f.Status != 0);
        }

        public async Task<IEnumerable<Faculty>> GetAllAsync()
        {
            return await _context.Faculties
                .Include(f => f.User)
                .Where(f => f.Status != 0)
                .ToListAsync();
        }

        public async Task<bool> AnyActiveByDepartmentAsync(int departmentId)
        {
            return await _context.Faculties.AnyAsync(f => f.DepartmentId == departmentId && f.Status != 0);
        }

        public async Task UpdateAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (DbExceptionHelper.IsUniqueConstraintViolation(ex))
            {
                throw new AlreadyExistsException("A user with this email or faculty code already exists.");
            }
        }
    }
}
