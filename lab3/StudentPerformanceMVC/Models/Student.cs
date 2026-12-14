using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace StudentPerformanceMVC.Models;

[Table("Students", Schema = "dbo")]
public class Student
{
    [Key]
    public int StudentID { get; set; }

    [Display(Name = "Прізвище")]
    [Required(ErrorMessage = "Заповніть це поле.")]
    [StringLength(50, ErrorMessage = "Максимум 50 символів.")]
    public string LastName { get; set; } = "";

    [Display(Name = "Ім’я")]
    [Required(ErrorMessage = "Заповніть це поле.")]
    [StringLength(50, ErrorMessage = "Максимум 50 символів.")]
    public string FirstName { get; set; } = "";

    [Display(Name = "По батькові")]
    [StringLength(50, ErrorMessage = "Максимум 50 символів.")]
    public string? MiddleName { get; set; }

    [Display(Name = "Домашня адреса")]
    [Required(ErrorMessage = "Заповніть це поле.")]
    [StringLength(200, ErrorMessage = "Максимум 200 символів.")]
    public string Address { get; set; } = "";

    [Display(Name = "Телефон")]
    [Required(ErrorMessage = "Заповніть це поле.")]
    [StringLength(20, ErrorMessage = "Максимум 20 символів.")]
    [Phone(ErrorMessage = "Введіть коректний номер телефону.")]
    public string Phone { get; set; } = "";

    [Display(Name = "Дата народження")]
    [DataType(DataType.Date)]
    public DateOnly BirthDate { get; set; }

    [Display(Name = "Стипендія, грн")]
    [Column(TypeName = "decimal(10,2)")]
    [Range(0.0, 99999999.99, ErrorMessage = "Сума має бути від 0 до 99 999 999,99 грн.")]
    public decimal ScholarshipAmount { get; set; }

    [NotMapped]
    public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();
}
