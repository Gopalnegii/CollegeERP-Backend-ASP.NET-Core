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
    public class SemesterRepository : ISemesterRepository
    {
        private readonly CollegeERPDbContext _context;

        public SemesterRepository(CollegeERPDbContext context)
        {
            _context = context;
        }

        public async Task<Semester> CreateAsync(Semester semester)
        {
            await _context.Semesters.AddAsync(semester);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (DbExceptionHelper.IsUniqueConstraintViolation(ex))
            {
                throw new AlreadyExistsException($"Semester {semester.SemesterNo} already exists for course {semester.CourseId}.");
            }
            catch (DbUpdateException ex) when (DbExceptionHelper.IsForeignKeyViolation(ex))
            {
                throw new KeyNotFoundException("Course not found.");
            }
            return semester;
        }

        public async Task<Semester?> GetByIdAsync(int semesterId)
        {
            return await _context.Semesters
                .FirstOrDefaultAsync(s => s.SemesterId == semesterId && s.Status != 0);
        }

        public async Task<IEnumerable<Semester>> GetByCourseIdAsync(int courseId)
        {
            return await _context.Semesters
                .Where(s => s.CourseId == courseId && s.Status != 0)
                .OrderBy(s => s.SemesterNo)
                .ToListAsync();
        }

        public async Task<IEnumerable<Semester>> GetAllAsync()
        {
            return await _context.Semesters
                .Where(s => s.Status != 0)
                .OrderBy(s => s.CourseId)
                .ThenBy(s => s.SemesterNo)
                .ToListAsync();
        }

        public async Task UpdateAsync(Semester semester)
        {
            _context.Semesters.Update(semester);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (DbExceptionHelper.IsUniqueConstraintViolation(ex))
            {
                throw new AlreadyExistsException($"Semester {semester.SemesterNo} already exists for course {semester.CourseId}.");
            }
            catch (DbUpdateException ex) when (DbExceptionHelper.IsForeignKeyViolation(ex))
            {
                throw new KeyNotFoundException("Course not found.");
            }
        }
    }
}
