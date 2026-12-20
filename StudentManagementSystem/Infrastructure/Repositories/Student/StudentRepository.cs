using Application.IRepositories.Student;
using Domain.Entities.Student;
using Infrastructure.Data;
using Infrastructure.Repositories.Common;

namespace Infrastructure.Repositories.Student
{
    public class StudentRepository : Repository<StudentDetail>,IStudentRespository
    {
        public readonly ApplicationDbContext _context;
        public StudentRepository(ApplicationDbContext context): base(context)
        {
            _context = context;
        }
        
    }
}
