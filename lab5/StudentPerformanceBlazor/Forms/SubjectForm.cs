using System.ComponentModel.DataAnnotations;
using StudentPerformanceBlazor.Models;

namespace StudentPerformanceBlazor.Forms;

// Окрема копія даних для EditForm. Скасування не змінює початковий рядок.
public class SubjectForm
{
    public int Id { get; set; }

    [Display(Name = "Назва предмета")]
    [Required(ErrorMessage = "Заповніть поле «Назва предмета».")]
    [StringLength(100, ErrorMessage = "Максимальна довжина — 100 символів.")]
    public string? SubjectName { get; set; }

    [Display(Name = "Викладач")]
    [Required(ErrorMessage = "Заповніть поле «Викладач».")]
    [Range(1, int.MaxValue, ErrorMessage = "Виберіть значення зі списку.")]
    public int? TeacherID { get; set; }

    public static SubjectForm From(Subject row) => new()
    {
        Id = row.SubjectID,
        SubjectName = row.SubjectName,
        TeacherID = row.TeacherID,
    };

    // Первинний ключ та відображувані назви з пов’язаних таблиць не змінюємо.
    public void ApplyTo(Subject row)
    {
        row.SubjectName = SubjectName!.Trim();
        row.TeacherID = TeacherID.GetValueOrDefault();
    }
}
