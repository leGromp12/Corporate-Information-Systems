using System.ComponentModel.DataAnnotations;
using StudentPerformanceRazor.Models;

namespace StudentPerformanceRazor.Contracts;

// API та Razor Pages використовують однакові поля і правила валідації.
public class ExamResultDto
{
    public int Id { get; set; }

    [Display(Name = "Студент")]
    [Required(ErrorMessage = "Заповніть поле «Студент».")]
    [Range(1, int.MaxValue, ErrorMessage = "Виберіть значення зі списку.")]
    public int? StudentID { get; set; }

    [Display(Name = "Предмет")]
    [Required(ErrorMessage = "Заповніть поле «Предмет».")]
    [Range(1, int.MaxValue, ErrorMessage = "Виберіть значення зі списку.")]
    public int? SubjectID { get; set; }

    [Display(Name = "Дата складання")]
    [Required(ErrorMessage = "Заповніть поле «Дата складання».")]
    [DataType(DataType.Date)]
    public DateOnly? ExamDate { get; set; }

    [Display(Name = "Оцінка")]
    [Required(ErrorMessage = "Заповніть поле «Оцінка».")]
    [Range(0, 100, ErrorMessage = "Оцінка має бути від 0 до 100.")]
    public int? Grade { get; set; }

    public string? StudentName { get; set; }

    public string? SubjectName { get; set; }

    public static ExamResultDto From(ExamResult row) => new()
    {
        Id = row.ExamResultID,
        StudentID = row.StudentID,
        StudentName = row.Student.FullName,
        SubjectID = row.SubjectID,
        SubjectName = row.Subject.SubjectName,
        ExamDate = row.ExamDate,
        Grade = row.Grade,
    };

    // Первинний ключ та відображувані назви з пов’язаних таблиць не змінюємо.
    public void ApplyTo(ExamResult row)
    {
        row.StudentID = StudentID.GetValueOrDefault();
        row.SubjectID = SubjectID.GetValueOrDefault();
        row.ExamDate = ExamDate.GetValueOrDefault();
        row.Grade = Grade.GetValueOrDefault();
    }
}
