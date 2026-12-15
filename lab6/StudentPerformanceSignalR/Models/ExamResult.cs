using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentPerformanceSignalR.Models;

[Table("ExamResults", Schema = "dbo")]
public class ExamResult
{
    [Key]
    public int ExamResultID { get; set; }

    public int StudentID { get; set; }

    public int SubjectID { get; set; }

    public DateOnly ExamDate { get; set; }

    public int Grade { get; set; }

    public Student Student { get; set; } = null!;

    public Subject Subject { get; set; } = null!;
}
