using Microsoft.EntityFrameworkCore;
using StudentMS.Models;

namespace StudentMS.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Student> Students => Set<Student>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Enrollment> Enrollments => Set<Enrollment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Student: unique email
            modelBuilder.Entity<Student>(e =>
            {
                e.HasIndex(s => s.Email).IsUnique();
                e.Property(s => s.Email).HasMaxLength(150);
                e.Property(s => s.Name).HasMaxLength(100).IsRequired();
                e.Property(s => s.Phone).HasMaxLength(15);
            });

            // Course
            modelBuilder.Entity<Course>(e =>
            {
                e.Property(c => c.CourseName).HasMaxLength(150).IsRequired();
                e.Property(c => c.Fees).HasPrecision(10, 2);
            });

            // Enrollment: unique (StudentId, CourseId) pair
            modelBuilder.Entity<Enrollment>(e =>
            {
                e.HasIndex(en => new { en.StudentId, en.CourseId }).IsUnique();

                e.HasOne(en => en.Student)
                 .WithMany(s => s.Enrollments)
                 .HasForeignKey(en => en.StudentId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(en => en.Course)
                 .WithMany(c => c.Enrollments)
                 .HasForeignKey(en => en.CourseId)
                 .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
