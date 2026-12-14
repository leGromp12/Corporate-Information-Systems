using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace StudentPerformanceMVC.Models;

[Table("ExamResults", Schema = "dbo")]
public class ExamResult
{
    [Key]
    public int ExamResultID { get; set; }

    [Display(Name = "Студент")]
    [Range(1, int.MaxValue, ErrorMessage = "Виберіть значення зі списку.")]
    public int StudentID { get; set; }

    [Display(Name = "Предмет")]
    [Range(1, int.MaxValue, ErrorMessage = "Виберіть значення зі списку.")]
    public int SubjectID { get; set; }

    [Display(Name = "Дата складання")]
    [DataType(DataType.Date)]
    public DateOnly ExamDate { get; set; }

    [Display(Name = "Оцінка")]
    [Range(0, 100, ErrorMessage = "Оцінка має бути від 0 до 100.")]
    public int Grade { get; set; }

    [ValidateNever]
    public Student Student { get; set; } = null!;

    [ValidateNever]
    public Subject Subject { get; set; } = null!;
}
