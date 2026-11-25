using Application.DTOS.Student;
using Application.Interfaces.Student;
using Application.IRepositories;
using Domain.Entities.Student;

namespace Application.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRespository _studentRespository;

        public StudentService(IStudentRespository studentRespository)
        {
            _studentRespository = studentRespository;
        }

        public async Task<StudentDTO> CreateStudentAsync(StudentDTO dto)
        {
            var students = new StudentDetails
            {
                Name = dto.Name,
                Dob = dto.Dob,
                TotalPresent = dto.TotalPresent,

            };
            await _studentRespository.AddAsync(students);
            return dto;
        }

        public async Task<IEnumerable<StudentReadDTO>> GetAllStudentAsync()
        {
            var studententities=await _studentRespository.GetAllAsync();
            var students = studententities.Select(x => new StudentReadDTO
            {
                Name = x.Name ?? "-",
                Dob = x.Dob.ToString("yyyy-MM-dd") ?? "-",
                TotalPresent = x.TotalPresent.ToString() ?? "-",
                CreatedDate = x.CreatedDate.ToString("yyyy-MM-dd HH:mm tt") ?? "-",
                ModifiedDate = x.ModifiedDate?.ToString("yyyy-MM-dd HH:mm tt") ?? "-",
            }).ToList();

            return students;
        }
    }
}
