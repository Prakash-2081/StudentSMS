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
        public async Task<List<StudentDetail>> GetFilterStudentsAsync(string? filter)
        {
            var student =  _context
                              .StudentDetails
                              .Order()
                              .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter))
            {
                var term = filter.Trim();
                student = student.Where(x => x.Name.StartsWith(term) || x.StudentCode.StartsWith(term));
            }
            return await student.ToListAsync();
        }
        public async Task<bool> DeleteStudentAsync(Guid id)
        {
            using var transaction =  await _context.Database.BeginTransactionAsync();
            try
            {
                var studentEntity = await _context.StudentDetails.FindAsync(id);
                if (studentEntity == null)
                    return false;

                var studentHobbiesEntity = await _context.StudentHobby.Where(x=>x.StudentId == id).ToListAsync();
                var sickEntity = await _context.SickLeave.FirstOrDefaultAsync(x => x.StudentId == id);

                if (studentHobbiesEntity != null)
                {
                    _context.StudentHobby.RemoveRange(studentHobbiesEntity);
                }


                if (sickEntity != null)
                _context.SickLeave.Remove(sickEntity);


                _context.StudentDetails.Remove(studentEntity);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return true; 
                
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return false;
            }
        }
        public async Task<StudentDetail> AddStudentDetailsAsync(StudentDetail entity)
        {
            using var database = await _context.Database.BeginTransactionAsync();
            try
            {
                await _context.StudentDetails.AddAsync(entity);
                await _context.SaveChangesAsync();
                await _context.Database.CommitTransactionAsync();
                return entity;
            }
            catch (Exception ex)
            {
                await _context.Database.RollbackTransactionAsync();
                throw;
            }
        }

    }
}
