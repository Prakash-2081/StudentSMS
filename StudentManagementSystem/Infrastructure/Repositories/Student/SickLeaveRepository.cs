using Application.IRepositories.Student;
using Domain.Entities.Student;
using Infrastructure.Data;
using Infrastructure.Repositories.Common;

namespace Infrastructure.Repositories.Student
{
    public class SickLeaveRepository:Repository<SickLeave>,ISickLeaveRepository
    {
        private readonly ApplicationDbContext _context;

        public SickLeaveRepository(ApplicationDbContext context):base(context)
        {
            _context = context;
        }
    }
}
