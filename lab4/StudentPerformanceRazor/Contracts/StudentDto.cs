using System.ComponentModel.DataAnnotations;
using StudentPerformanceRazor.Models;

namespace StudentPerformanceRazor.Contracts;

// API та Razor Pages використовують однакові поля і правила валідації.
public class StudentDto : IValidatableObject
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

    [Display(Name = "Домашня адреса")]
    [Required(ErrorMessage = "Заповніть поле «Домашня адреса».")]
    [StringLength(200, ErrorMessage = "Максимальна довжина — 200 символів.")]
    public string? Address { get; set; }

    [Display(Name = "Телефон")]
    [Required(ErrorMessage = "Заповніть поле «Телефон».")]
    [StringLength(20, ErrorMessage = "Максимальна довжина — 20 символів.")]
    [Phone(ErrorMessage = "Введіть коректний номер телефону.")]
    public string? Phone { get; set; }

    [Display(Name = "Дата народження")]
    [Required(ErrorMessage = "Заповніть поле «Дата народження».")]
    [DataType(DataType.Date)]
    public DateOnly? BirthDate { get; set; }

    [Display(Name = "Стипендія, грн")]
    [Required(ErrorMessage = "Заповніть поле «Стипендія, грн».")]
    [Range(0.0, 99999999.99, ErrorMessage = "Сума має бути від 0 до 99 999 999,99 грн.")]
    public decimal? ScholarshipAmount { get; set; }

    public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (BirthDate.HasValue && BirthDate.Value > DateOnly.FromDateTime(DateTime.Today))
            yield return new ValidationResult("Дата народження не може бути в майбутньому.", new[] { nameof(BirthDate) });
        if (ScholarshipAmount is decimal amount && decimal.Round(amount, 2) != amount)
            yield return new ValidationResult("Вкажіть до двох десяткових знаків.", new[] { nameof(ScholarshipAmount) });
    }

    public static StudentDto From(Student row) => new()
    {
        Id = row.StudentID,
        LastName = row.LastName,
        FirstName = row.FirstName,
        MiddleName = row.MiddleName,
        Address = row.Address,
        Phone = row.Phone,
        BirthDate = row.BirthDate,
        ScholarshipAmount = row.ScholarshipAmount,
    };

    // Первинний ключ та відображувані назви з пов’язаних таблиць не змінюємо.
    public void ApplyTo(Student row)
    {
        row.LastName = LastName!.Trim();
        row.FirstName = FirstName!.Trim();
        row.MiddleName = MiddleName?.Trim();
        row.Address = Address!.Trim();
        row.Phone = Phone!.Trim();
        row.BirthDate = BirthDate.GetValueOrDefault();
        row.ScholarshipAmount = ScholarshipAmount.GetValueOrDefault();
    }
}
