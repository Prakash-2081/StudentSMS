using Application.IRepositories.Common;
using Domain.Entities.Student;

namespace Application.IRepositories.Student
{
    public interface IStudentRespository : IRepository<StudentDetail>
    {
        Task<List<StudentDetail>> GetAllStudentDetailsAsync();
        Task<StudentDetail> GetStudentDetailsByIdAsync(Guid id);
        Task<List<StudentDetail>> GetFilterStudentsAsync(string? filter);
        Task<bool> DeleteStudentAsync(Guid id);
        Task<StudentDetail> AddStudentDetailsAsync(StudentDetail entity);
    }
}
