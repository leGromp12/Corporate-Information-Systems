using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace StudentPerformanceMVC.Models;

[Table("Teachers", Schema = "dbo")]
public class Teacher
{
    [Key]
    public int TeacherID { get; set; }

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

    [NotMapped]
    public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();
}
