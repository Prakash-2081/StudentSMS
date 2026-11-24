using Application.DTOS.Student;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Student
{
    public interface IStudentService
    {
        Task<IEnumerable<StudentReadDTO>> GetAllStudentAsync();
        Task<StudentDTO> CreateStudentAsync(StudentDTO dto);
    }
}
