using System.ComponentModel.DataAnnotations;
using StudentPerformanceRazor.Models;

namespace StudentPerformanceRazor.Contracts;

// API та Razor Pages використовують однакові поля і правила валідації.
public class TeacherDto
{
    public int Id { get; set; }

    [Display(Name = "Прізвище")]
    [Required(ErrorMessage = "Заповніть поле «Прізвище».")]
    [StringLength(50, ErrorMessage = "Максимальна довжина — 50 символів.")]
    public string? LastName { get; set; }

    [Display(Name = "Ім’я")]
    [Required(ErrorMessage = "Заповніть поле «Ім’я».")]
    [StringLength(50, ErrorMessage = "Максимальна довжина — 50 символів.")]
    public string? FirstName { get; set; }

    [Display(Name = "По батькові")]
    [StringLength(50, ErrorMessage = "Максимальна довжина — 50 символів.")]
    public string? MiddleName { get; set; }

    public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();

    public static TeacherDto From(Teacher row) => new()
    {
        Id = row.TeacherID,
        LastName = row.LastName,
        FirstName = row.FirstName,
        MiddleName = row.MiddleName,
    };

    // Первинний ключ та відображувані назви з пов’язаних таблиць не змінюємо.
    public void ApplyTo(Teacher row)
    {
        row.LastName = LastName!.Trim();
        row.FirstName = FirstName!.Trim();
        row.MiddleName = MiddleName?.Trim();
    }
}
