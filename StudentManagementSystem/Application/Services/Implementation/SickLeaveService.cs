using Application.DTOS.StudentSickLeave;
using Application.Interfaces.Student;
using Application.IRepositories.Student;
using Application.Services.Common;
using Application.Services.Utilities;
using Domain.Entities.Common.Settings;
using Domain.Entities.Student;
using Microsoft.Extensions.Options;

namespace Application.Services.Implementation
{
    public class SickLeaveService : ISickLeaveService
    {
        private readonly ISickLeaveRepository _sickLeaveRepository;
        private readonly LeavePeriodSetting _leavePeriodSetting;
        public SickLeaveService(ISickLeaveRepository sickLeaveRepository, IOptions<LeavePeriodSetting> options)
        {
            _sickLeaveRepository = sickLeaveRepository;
            _leavePeriodSetting = options.Value;
        }
        public async Task<ApiResponse> CreateSickLeaveAsync(StudentSickLeaveCreateDTO dto)
        {
            try
            {
                var EarliestAllowedTime =  _leavePeriodSetting.EarliestAllowedTime;
                var LastestAllowedTime = _leavePeriodSetting.LatestAllowedTime;

                var nepalTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Kathmandu");
                var currentTime = TimeZoneInfo
                                    .ConvertTime(DateTimeOffset.UtcNow, nepalTimeZone)
                                    .TimeOfDay;

                if (currentTime < EarliestAllowedTime || currentTime > LastestAllowedTime)
                {
                    return ApiResponseConverter.SetFailed($"Try between {EarliestAllowedTime} and {LastestAllowedTime}");
                }
                var entity = new SickLeave
                {
                    StartDate = dto.StartDate,
                    EndDate = dto.EndDate,
                    Reason = dto.Reason,
                    Status = dto.Status,
                    StudentId = dto.StudentId
                };
                await _sickLeaveRepository.AddAsync(entity);
                return ApiResponseConverter.SetSuccess($"Sick Leave Saved Successfullys");
            }
            catch(Exception ex)
            {
                return ApiResponseConverter.SetFailed<StudentSickLeaveCreateDTO>($"An error occured while saving the SickLeave");
            }
        }
    }
}
