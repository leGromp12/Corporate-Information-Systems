using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentPerformanceSignalR.Models;

[Table("Students", Schema = "dbo")]
public class Student
{
    [Key]
    public int StudentID { get; set; }

    public string LastName { get; set; } = "";

    public string FirstName { get; set; } = "";

    public string? MiddleName { get; set; }

    public string Address { get; set; } = "";

    public string Phone { get; set; } = "";

    public DateOnly BirthDate { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal ScholarshipAmount { get; set; }

    [NotMapped]
    public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();
}
