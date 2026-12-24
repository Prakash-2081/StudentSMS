using Domain.Entities.Student;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<StudentDetail> StudentDetails { get; set; }
        public DbSet<SickLeave> SickLeave { get; set; }
        public DbSet<Hobby> Hobby { get; set; }
        public DbSet<StudentHobby> StudentHobby { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<StudentDetail>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.HasOne(x => x.Grade)
               .WithMany(x => x.StudentDetails)
               .HasForeignKey(x=>x.GradeId)
               .OnDelete(DeleteBehavior.Restrict);
                
            });

            modelBuilder.Entity<StudentHobby>(entity =>
            {
                entity.HasKey(x => new { x.StudentId, x.HobbyId });

                entity.HasOne(x => x.Hobby)
               .WithMany(x => x.StudentHobbies)
               .HasForeignKey(x=>x.HobbyId)
               .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.StudentDetail)
               .WithMany(x => x.StudentHobbies)
               .HasForeignKey(x=>x.StudentId)
               .OnDelete(DeleteBehavior.Restrict);
                
            });

        }
    }
}