using Application.DTOS.Student;
using Application.Services.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Student
{
    public interface IStudentService
    {
        Task<IEnumerable<StudentReadDTO>> GetAllStudentAsync();
        Task<ApiResponse> CreateStudentAsync(StudentCreateDTO dto);
        Task<ApiResponse> UpdateStudentAsync(StudentUpdateDTO dto);
    }
}
