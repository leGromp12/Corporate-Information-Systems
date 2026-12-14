using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace StudentPerformanceMVC.Models;

[Table("Subjects", Schema = "dbo")]
public class Subject
{
    [Key]
    public int SubjectID { get; set; }

    [Display(Name = "Назва предмета")]
    [Required(ErrorMessage = "Заповніть це поле.")]
    [StringLength(100, ErrorMessage = "Максимум 100 символів.")]
    public string SubjectName { get; set; } = "";

    [Display(Name = "Викладач")]
    [Range(1, int.MaxValue, ErrorMessage = "Виберіть значення зі списку.")]
    public int TeacherID { get; set; }

    [ValidateNever]
    public Teacher Teacher { get; set; } = null!;
}
