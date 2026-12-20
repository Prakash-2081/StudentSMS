using Application.Interfaces.Student;
using Application.Services.Implementation;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Extensions.Student
{
    public static class StudentServiceConfiguration
    {
        public static void AddStudentServiceConfiguration(this IServiceCollection services)
        {
            services.AddScoped<IStudentService, StudentService>();
            services.AddScoped<ISickLeaveService, SickLeaveService>();
        }
    }
}
