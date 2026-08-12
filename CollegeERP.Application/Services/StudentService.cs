using CollegeERP.Application.Interfaces.Repositories;
using CollegeERP.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeERP.Application.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IUserRepository _userRepository;
        public StudentService(IStudentRepository studentRepository, IUserRepository userRepository)
        {
            _studentRepository = studentRepository;
            _userRepository = userRepository;
        }



    }
}
