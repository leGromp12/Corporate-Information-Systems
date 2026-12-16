using System.ComponentModel.DataAnnotations;
using JournalUI.Models;

namespace JournalUI.Forms;

// Модель редагування. До бази записуються лише поля, перелічені в ApplyTo.
public class ExamResultForm : JournalForm
{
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
    public DateOnly? ExamDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Display(Name = "Оцінка")]
    [Required(ErrorMessage = "Заповніть поле «Оцінка».")]
    [Range(0, 100, ErrorMessage = "Оцінка має бути від 0 до 100.")]
    public int? Grade { get; set; }

    public static ExamResultForm From(ExamResult row) => WithVersion(new ExamResultForm
    {
        Id = row.ExamResultID,
        StudentID = row.StudentID,
        SubjectID = row.SubjectID,
        ExamDate = row.ExamDate,
        Grade = row.Grade,
    });

    // Первинний ключ та відображувані назви з пов’язаних таблиць не змінюємо.
    public void ApplyTo(ExamResult row)
    {
        row.StudentID = StudentID.GetValueOrDefault();
        row.SubjectID = SubjectID.GetValueOrDefault();
        row.ExamDate = ExamDate.GetValueOrDefault();
        row.Grade = Grade.GetValueOrDefault();
    }
}
