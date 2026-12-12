using Application.IRepositories.Common;
using Domain.Entities.Student;

namespace Application.IRepositories
{
    public interface IStudentRespository : IRepository<StudentDetails>
    {
    }
}
