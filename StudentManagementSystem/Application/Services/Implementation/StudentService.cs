using Application.DTOS.Student;
using Application.Interfaces.Student;
using Application.IRepositories.Student;
using Application.Services.Common;
using Application.Services.Utilities;
using Domain.Entities.Student;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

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
        private static List<StudentHobby> ParseStudentHobbies(List<int> hobbiesId)
        {
            return hobbiesId.Select(x => new StudentHobby
            {
                HobbyId = x,
            }).ToList();
        }
        public async Task<ApiResponse> CreateStudentAsync(StudentCreateDTO dto)
        {
            try
            {
                var students = new StudentDetail
                {
                    Name = dto.Name,
                    Dob = dto.Dob,
                    GradeId = dto.GradeId,
                    StudentCode = dto.StudentCode,
                    Gender = dto.Gender,
                     CreatedDate=DateTimeOffset.UtcNow,
                    StudentHobbies = ParseStudentHobbies(dto.HobbyIds)
                };
                await _studentRespository.AddStudentDetailsAsync(students);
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
                entity.GradeId = dto.GradeId;
                entity.StudentCode = dto.StudentCode;                 
                entity.ModifiedDate = DateTimeOffset.UtcNow;
                entity.StudentCode = dto.StudentCode;
                entity.Gender = dto.Gender;
                entity.StudentHobbies = ParseStudentHobbies(dto.HobbyIds);

                await _studentRespository.UpdateAsync(entity);
                return ApiResponseConverter.SetSuccess("Successfully Updated");
            }
            catch(Exception ex)
            {
                return ApiResponseConverter.SetFailed("An Error occured while updating.");
            }
        }
        public async Task<ApiResponse<StudentReadDTO>> GetAllStudentAsync()
        {
            try
            {
                const string cacheKey = "students:all";
                // 1. Check Redis first
                var cachedData = await _cache.GetStringAsync(cacheKey);

                if (cachedData != null)
                {
                    var cachedStudents =
                        JsonSerializer.Deserialize<List<StudentReadDTO>>(cachedData);

                    return ApiResponseConverter.SetSuccess(cachedStudents!);
                }

                var studententities = await _studentRespository.GetAllStudentDetailsAsync();

                var students = studententities.Select(x => new StudentReadDTO
                {
                    Name = x.Name ?? "-",
                    StudentReadDTORemainDetails = new StudentReadDTORemainDetails
                    {
                        Dob = x.Dob.ToString("yyyy-MM-dd") ?? "-",
                         
                    },
                    IsActive = x.IsActive == true ? "Yes" : "No",
                    StudentCode = x.StudentCode.ToString(),
                    Grade = x.Grade.Name.ToString(),
                    CreatedDate = x.CreatedDate.ToString("yyyy-MM-dd HH:mm tt") ?? "-",
                    ModifiedDate = x.ModifiedDate?.ToString("yyyy-MM-dd HH:mm tt") ?? "-",
                }).ToList();

                await _cache.SetStringAsync(
                 cacheKey,
                 JsonSerializer.Serialize(students),
                 new DistributedCacheEntryOptions
                 {
                     AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                 });

                return ApiResponseConverter.SetSuccess(students);
            }
            catch (Exception ex)
            {
                return ApiResponseConverter.SetFailed<StudentReadDTO>("An Error occured while Retrieving Students");
            }

        }
        public async Task<ApiResponse<StudentReadDTO>> GetStudentByIdAsync(Guid id)
        {
            try
            {
                var studententities=await _studentRespository.GetStudentDetailsByIdAsync(id);
                var students = new StudentReadDTO
                {
                    Name = studententities.Name ?? "-",
                    StudentReadDTORemainDetails = new StudentReadDTORemainDetails
                    {
                         Dob= studententities.Dob.ToString("yyyy-MM-dd") ?? "-",
                         HobbyIds=studententities.StudentHobbies.Select(x=>x.Hobby.Name.ToString()).ToList()
                    },
                    IsActive=studententities.IsActive==true ? "Yes": "No",
                    Gender= studententities.Gender == true ? "Yes" : "No",
                    StudentCode=studententities.StudentCode.ToString(),
                    Grade=studententities.Grade.Name.ToString(),
                    CreatedDate = studententities.CreatedDate.ToString("yyyy-MM-dd HH:mm tt") ?? "-",
                    ModifiedDate = studententities.ModifiedDate?.ToString("yyyy-MM-dd HH:mm tt") ?? "-",
                };
                return ApiResponseConverter.SetSuccess(students);
            }
            catch(Exception ex)
            {
                return ApiResponseConverter.SetFailed<StudentReadDTO>("An Error occured while Retrieving Student");
            }
        }
        public async Task<ApiResponse> DeleteStudentAsync(Guid id)
        {
            try
            {
                if (id==Guid.Empty)
                {
                    return ApiResponseConverter.SetFailed($"Id cannot be null");
                }
                var deleteStudent=await _studentRespository.DeleteStudentAsync(id);

                if (!deleteStudent)
                {
                    return ApiResponseConverter.SetFailed($"Student with {id} not exist");
                }
                return ApiResponseConverter.SetSuccess($"Student with {id} deleted Successfully");
            }
            catch (Exception ex)
            {
                return ApiResponseConverter.SetFailed("An Error occured while Deleting Student");
            }
        }
        public async Task<ApiResponse> GetFilteredStudentsAsync(string? filter)
        {
            try
            {
                await _studentRespository.GetFilterStudentsAsync(filter);
                return ApiResponseConverter.SetSuccess($"Student Fetched Successfully");
            }
            catch (Exception ex)
            {
                return ApiResponseConverter.SetFailed("An Error occured while Filtering Student");
            }
        }
    }
}
