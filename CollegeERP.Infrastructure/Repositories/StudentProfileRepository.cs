using CollegeERP.Application.Interfaces.Repositories;
using CollegeERP.Domain.Data.Entities;
using CollegeERP.Infrastructure.Data.Context;
using CollegeERP.Infrastructure.Helpers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeERP.Infrastructure.Repositories
{
    public class StudentProfileRepository:IStudentProfileRepository
    {
        private readonly CollegeERPDbContext _context;
        public StudentProfileRepository(CollegeERPDbContext context)
        {
            _context = context;
        }

        public async Task<StudentProfile> CreateAsync(StudentProfile studentProfile)
        {
            await _context.StudentProfiles.AddAsync(studentProfile);
            await _context.SaveChangesAsync();
            return studentProfile;
        }

        public async Task<StudentProfile?> GetByIdAsync(int studentId)
        {
            return await _context.StudentProfiles.FirstOrDefaultAsync(sp => sp.StudentId == studentId);
        }

        public async Task<StudentProfile> UpdateAsync(StudentProfile studentProfile)
        {
            _context.StudentProfiles.Update(studentProfile);
            
            
            await _context.SaveChangesAsync();
            
           
            return studentProfile;
        }
    }
}
