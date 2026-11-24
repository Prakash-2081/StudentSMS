using Application.IRepositories;
using Domain.Entities.Student;
using Infrastructure.Data;
using Infrastructure.Repositories.Common;

namespace Infrastructure.Repositories
{
    public class StudentRepository : Repository<StudentDetails>,IStudentRespository
    {
        public readonly ApplicationDbContext _context;
        public StudentRepository(ApplicationDbContext context): base(context)
        {
            _context = context;
        }
        
    }
}
