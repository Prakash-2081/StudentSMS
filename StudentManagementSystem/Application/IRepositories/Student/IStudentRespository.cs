using Application.IRepositories.Common;
using Domain.Entities.Student;

namespace Application.IRepositories.Student
{
    public interface IStudentRespository : IRepository<StudentDetail>
    {
    }
}
