using Application.DTOS.Student;
using Application.Services.Common;

namespace Application.Interfaces.Student
{
    public interface IStudentService
    {
        Task<ApiResponse> UpdateStudentAsync(StudentUpdateDTO dto);
        Task<ApiResponse<StudentReadDTO>> GetAllStudentAsync();
        Task<ApiResponse> CreateStudentAsync(StudentCreateDTO dto);
        Task<ApiResponse<StudentReadDTO>> GetStudentByIdAsync(Guid id);
        Task<ApiResponse> DeleteStudentAsync(Guid id);
        Task<ApiResponse> GetFilteredStudentsAsync(string? filter);
    }
}
