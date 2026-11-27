using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GradingSystem.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace GradingSystem.DAL.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Student> Students => Set<Student>();
    public DbSet<AcademicYear> AcademicYears => Set<AcademicYear>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<StudentGrade> StudentGrades => Set<StudentGrade>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Student>(e =>
        {
            e.Property(x => x.Name).IsRequired().HasMaxLength(100);
            e.Property(x => x.NationalId).IsRequired().HasMaxLength(14);
            e.HasIndex(x => x.NationalId).IsUnique();
            e.HasOne(x => x.AcademicYear)
             .WithMany(y => y.Students)
             .HasForeignKey(x => x.AcademicYearId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<StudentGrade>(e =>
        {
            e.HasIndex(x => new { x.StudentId, x.SubjectId }).IsUnique();
            e.HasOne(x => x.Student)
             .WithMany(s => s.Grades)
             .HasForeignKey(x => x.StudentId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Subject)
             .WithMany(s => s.Grades)
             .HasForeignKey(x => x.SubjectId)
             .OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Term1).HasPrecision(5, 2);
            e.Property(x => x.Term2).HasPrecision(5, 2);
        });

        b.Entity<AcademicYear>().HasData(
            new AcademicYear { Id = 1, Name = "1st Primary" },
            new AcademicYear { Id = 2, Name = "2nd Primary" },
            new AcademicYear { Id = 3, Name = "3rd Primary" },
            new AcademicYear { Id = 4, Name = "4th Primary" },
            new AcademicYear { Id = 5, Name = "5th Primary" },
            new AcademicYear { Id = 6, Name = "6th Primary" });

        b.Entity<Subject>().HasData(
            new Subject { Id = 1, Name = "Arabic" },
            new Subject { Id = 2, Name = "Science" },
            new Subject { Id = 3, Name = "Math" },
            new Subject { Id = 4, Name = "English" });
    }
}
