using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentPerformanceSignalR.Models;

[Table("Subjects", Schema = "dbo")]
public class Subject
{
    [Key]
    public int SubjectID { get; set; }

    public string SubjectName { get; set; } = "";

    public int TeacherID { get; set; }

    public Teacher Teacher { get; set; } = null!;
}
