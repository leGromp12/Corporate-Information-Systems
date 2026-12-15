using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentPerformanceSignalR.Models;

[Table("Teachers", Schema = "dbo")]
public class Teacher
{
    [Key]
    public int TeacherID { get; set; }

    public string LastName { get; set; } = "";

    public string FirstName { get; set; } = "";

    public string? MiddleName { get; set; }

    [NotMapped]
    public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();
}
