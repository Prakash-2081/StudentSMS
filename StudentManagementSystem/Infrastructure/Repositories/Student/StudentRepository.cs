using Application.IRepositories.Student;
using Domain.Entities.Student;
using Infrastructure.Data;
using Infrastructure.Repositories.Common;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Student
{
    public class StudentRepository : Repository<StudentDetail>,IStudentRespository
    {
        public readonly ApplicationDbContext _context;
        public StudentRepository(ApplicationDbContext context): base(context)
        {
            _context = context;
        }
        public async Task<List<StudentDetail>> GetAllStudentDetailsAsync()
        {
            var students= await _context
                                    .StudentDetails
                                    .Include(x=>x.Grade)
                                    .Include(x=>x.StudentHobbies)
                                    .ThenInclude(x=>x.Hobby)
                                    .OrderByDescending(x=>x.Id)
                                    .ToListAsync();
            return students;
        }
        public async Task<StudentDetail> GetStudentDetailsByIdAsync(Guid id)
        {
            var student= await _context
                                    .StudentDetails
                                    .Include(x=>x.Grade)
                                    .Include(x=>x.StudentHobbies)
                                    .ThenInclude(x=>x.Hobby)
                                    .OrderByDescending(x=>x.Id)
                                    .FirstOrDefaultAsync(x=>x.Id==id);
            if (student == null)
            {
                throw new Exception("Student Cannot found");
            }
            return student;
        }
        
    }
}
