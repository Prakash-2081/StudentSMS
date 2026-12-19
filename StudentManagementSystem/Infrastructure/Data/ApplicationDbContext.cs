using Domain.Entities.Student;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options) { }
        public DbSet<StudentDetail> StudentDetails { get; set; }
        public DbSet<SickLeave> SickLeaves { get; set; }
    }
}
