using Microsoft.EntityFrameworkCore;
using StudentPerformanceSignalR.Models;

namespace StudentPerformanceSignalR.Data;

// Працюємо з чотирма вже наявними таблицями з лабораторної № 1.
public class StudentPerformanceContext(DbContextOptions<StudentPerformanceContext> options)
    : DbContext(options)
{
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<ExamResult> ExamResults => Set<ExamResult>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Subject>().HasOne(p => p.Teacher).WithMany()
            .HasForeignKey(p => p.TeacherID).OnDelete(DeleteBehavior.Restrict);
        model.Entity<ExamResult>().HasOne(e => e.Student).WithMany()
            .HasForeignKey(e => e.StudentID).OnDelete(DeleteBehavior.Restrict);
        model.Entity<ExamResult>().HasOne(e => e.Subject).WithMany()
            .HasForeignKey(e => e.SubjectID).OnDelete(DeleteBehavior.Restrict);

        // EF перевіряє вихідні значення в WHERE під час UPDATE і DELETE.
        // Додатковий стовпець rowversion у спільній базі не потрібен.
        foreach (var entity in model.Model.GetEntityTypes())
        {
            if (!Database.IsSqlServer()) entity.SetSchema(null);
            foreach (var property in entity.GetProperties())
                if (!property.IsPrimaryKey()) property.IsConcurrencyToken = true;
        }
    }
}
