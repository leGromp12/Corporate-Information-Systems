using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using StudentPerformanceSignalR.Data;
using StudentPerformanceSignalR.Forms;
using StudentPerformanceSignalR.Models;

namespace StudentPerformanceSignalR.Services;

// Невеликий навчальний журнал повертаємо за один виклик SignalR.
// Кожний список містить тільки поля форми, ідентифікатор і версію.
public sealed record JournalData(StudentForm[] Students, TeacherForm[] Teachers,
    SubjectForm[] Subjects, ExamResultForm[] ExamResults, bool Demo);


public class JournalService(IDbContextFactory<StudentPerformanceContext> factory)
{
    public async Task<JournalData> GetJournalAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        var students = await db.Students.AsNoTracking().OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName).ThenBy(x => x.StudentID).ToListAsync();
        var teachers = await db.Teachers.AsNoTracking().OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName).ThenBy(x => x.TeacherID).ToListAsync();
        var subjects = await db.Subjects.AsNoTracking().OrderBy(x => x.SubjectName)
            .ThenBy(x => x.SubjectID).ToListAsync();
        var exams = await db.ExamResults.AsNoTracking().OrderBy(x => x.Student.LastName)
            .ThenBy(x => x.Student.FirstName).ThenBy(x => x.ExamDate)
            .ThenBy(x => x.ExamResultID).ToListAsync();
        return new JournalData(students.Select(StudentForm.From).ToArray(),
            teachers.Select(TeacherForm.From).ToArray(), subjects.Select(SubjectForm.From).ToArray(),
            exams.Select(ExamResultForm.From).ToArray(), !db.Database.IsSqlServer());
    }

    private static void Validate(object input) =>
        Validator.ValidateObject(input, new ValidationContext(input), validateAllProperties: true);

    public async Task<int> SaveStudentAsync(StudentForm input)
    {
        Validate(input);
        await using var db = await factory.CreateDbContextAsync();
        Student row;
        if (input.Id == 0)
        {
            row = new Student();
            db.Students.Add(row);
        }
        else
        {
            row = await db.Students.FindAsync(input.Id)
                ?? throw new ValidationException("Запис уже видалено. Оновіть список.");
            StudentForm.From(row).CheckVersion(input.Version);
        }
        input.ApplyTo(row);
        await db.SaveChangesAsync();
        return row.StudentID;
    }

    public async Task DeleteStudentAsync(int id, string version)
    {
        await using var db = await factory.CreateDbContextAsync();
        var row = await db.Students.FindAsync(id)
            ?? throw new ValidationException("Запис уже видалено. Оновіть список.");
        StudentForm.From(row).CheckVersion(version);
        if (await db.ExamResults.AnyAsync(x => x.StudentID == id))
            throw new ValidationException("Неможливо видалити студента, поки в нього є результати іспитів.");
        db.Students.Remove(row);
        await db.SaveChangesAsync();
    }

    public async Task<int> SaveTeacherAsync(TeacherForm input)
    {
        Validate(input);
        await using var db = await factory.CreateDbContextAsync();
        Teacher row;
        if (input.Id == 0)
        {
            row = new Teacher();
            db.Teachers.Add(row);
        }
        else
        {
            row = await db.Teachers.FindAsync(input.Id)
                ?? throw new ValidationException("Запис уже видалено. Оновіть список.");
            TeacherForm.From(row).CheckVersion(input.Version);
        }
        input.ApplyTo(row);
        await db.SaveChangesAsync();
        return row.TeacherID;
    }

    public async Task DeleteTeacherAsync(int id, string version)
    {
        await using var db = await factory.CreateDbContextAsync();
        var row = await db.Teachers.FindAsync(id)
            ?? throw new ValidationException("Запис уже видалено. Оновіть список.");
        TeacherForm.From(row).CheckVersion(version);
        if (await db.Subjects.AnyAsync(x => x.TeacherID == id))
            throw new ValidationException("За викладачем закріплено предмети. Спочатку призначте для них іншого викладача.");
        db.Teachers.Remove(row);
        await db.SaveChangesAsync();
    }

    public async Task<int> SaveSubjectAsync(SubjectForm input)
    {
        Validate(input);
        await using var db = await factory.CreateDbContextAsync();
        if (!await db.Teachers.AnyAsync(x => x.TeacherID == input.TeacherID))
            throw new ValidationException("Поле «Викладач» посилається на відсутній запис. Оновіть список.");
        Subject row;
        if (input.Id == 0)
        {
            row = new Subject();
            db.Subjects.Add(row);
        }
        else
        {
            row = await db.Subjects.FindAsync(input.Id)
                ?? throw new ValidationException("Запис уже видалено. Оновіть список.");
            SubjectForm.From(row).CheckVersion(input.Version);
        }
        input.ApplyTo(row);
        await db.SaveChangesAsync();
        return row.SubjectID;
    }

    public async Task DeleteSubjectAsync(int id, string version)
    {
        await using var db = await factory.CreateDbContextAsync();
        var row = await db.Subjects.FindAsync(id)
            ?? throw new ValidationException("Запис уже видалено. Оновіть список.");
        SubjectForm.From(row).CheckVersion(version);
        if (await db.ExamResults.AnyAsync(x => x.SubjectID == id))
            throw new ValidationException("Неможливо видалити предмет, поки є результати іспитів із нього.");
        db.Subjects.Remove(row);
        await db.SaveChangesAsync();
    }

    public async Task<int> SaveExamResultAsync(ExamResultForm input)
    {
        Validate(input);
        await using var db = await factory.CreateDbContextAsync();
        if (!await db.Students.AnyAsync(x => x.StudentID == input.StudentID))
            throw new ValidationException("Поле «Студент» посилається на відсутній запис. Оновіть список.");
        if (!await db.Subjects.AnyAsync(x => x.SubjectID == input.SubjectID))
            throw new ValidationException("Поле «Предмет» посилається на відсутній запис. Оновіть список.");
        ExamResult row;
        if (input.Id == 0)
        {
            row = new ExamResult();
            db.ExamResults.Add(row);
        }
        else
        {
            row = await db.ExamResults.FindAsync(input.Id)
                ?? throw new ValidationException("Запис уже видалено. Оновіть список.");
            ExamResultForm.From(row).CheckVersion(input.Version);
        }
        input.ApplyTo(row);
        await db.SaveChangesAsync();
        return row.ExamResultID;
    }

    public async Task DeleteExamResultAsync(int id, string version)
    {
        await using var db = await factory.CreateDbContextAsync();
        var row = await db.ExamResults.FindAsync(id)
            ?? throw new ValidationException("Запис уже видалено. Оновіть список.");
        ExamResultForm.From(row).CheckVersion(version);
        db.ExamResults.Remove(row);
        await db.SaveChangesAsync();
    }
}
