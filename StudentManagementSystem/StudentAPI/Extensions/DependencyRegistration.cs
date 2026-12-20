namespace StudentAPI.Extensions
{
    public static class DependencyRegistration
    {
        public static void AddPresentation(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", policy =>
                {
                    policy.WithOrigins(
                        "http://127.0.0.1:5500",
                        "http://localhost:5173"
                    )
                    .AllowAnyHeader()
                    .AllowAnyMethod();
                });
            });

            services.AddStackExchangeRedisCache(x =>
            {
                x.Configuration = configuration.GetConnectionString("Redis");
                x.InstanceName = "Redist_Test_Prakash";
            });
        }
    }
}
