using Application.DTOS.StudentSickLeave;
using Application.Services.Common;

namespace Application.Interfaces.Student
{
    public interface ISickLeaveService
    {
        Task<ApiResponse> CreateSickLeaveAsync(StudentSickLeaveCreateDTO dto); 
    }
}
