using Application.IRepositories.Student;
using Domain.Entities.Common.Settings;
using Infrastructure.Data;
using Infrastructure.Repositories.Student;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Extensions.Student
{
    public static class StudentDataConfiguration
    {
        public static void AddStudentDataConfiguration(this IServiceCollection services,IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            services.AddDbContext<ApplicationDbContext>(x => x.UseSqlServer(connectionString));

            var leavePeriodSetting = configuration.GetSection(LeavePeriodSetting.SectionName);
            services.Configure<LeavePeriodSetting>(leavePeriodSetting);

            services.AddScoped<IStudentRespository, StudentRepository>();
            services.AddScoped<ISickLeaveRepository, SickLeaveRepository>();
        }
    }
}
