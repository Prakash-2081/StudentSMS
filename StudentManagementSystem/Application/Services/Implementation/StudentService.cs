using Application.DTOS.Student;
using Application.Interfaces.Student;
using Application.IRepositories;
using Application.Services.Common;
using Application.Services.Utilities;
using Domain.Entities.Student;
using Microsoft.Extensions.Caching.Distributed;

namespace Application.Services.Implementation
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRespository _studentRespository;
        private readonly IDistributedCache _cache;

        public StudentService(IStudentRespository studentRespository, IDistributedCache cache)
        {
            _studentRespository = studentRespository;
            _cache = cache;
        }

        public async Task<ApiResponse> CreateStudentAsync(StudentCreateDTO dto)
        {
            try
            {
                var students = new StudentDetails
                {
                    Name = dto.Name,
                    Dob = dto.Dob,
                    TotalPresent = dto.TotalPresent,

                };
                await _studentRespository.AddAsync(students);
                return ApiResponseConverter.SetSuccess("Successfully Saved");
            }
            catch (Exception ex)
            {
                return ApiResponseConverter.SetFailed("An Error occured while saving.");
            }
        }
        public async Task<ApiResponse> UpdateStudentAsync(StudentUpdateDTO dto)
        {
            try
            {
                var entity=await _studentRespository.GetByIdAsync(dto.Id);
                if (entity == null)
                    throw new Exception("Student not found.");

                entity.Name = dto.Name;
                entity.Dob = dto.Dob;
                entity.TotalPresent = dto.TotalPresent;
                entity.ModifiedDate = DateTimeOffset.UtcNow;

                await _studentRespository.UpdateAsync(entity);
                return ApiResponseConverter.SetSuccess("Successfully Updated");
            }
            catch(Exception ex)
            {
                return ApiResponseConverter.SetFailed("An Error occured while updating.");
            }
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
