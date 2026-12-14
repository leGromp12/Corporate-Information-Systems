using System;
using System.Collections.Generic;

namespace StudentPerformanceEFApp.Models;

public partial class Teacher
{
    public int TeacherId { get; set; }

    public string LastName { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string? MiddleName { get; set; }

    public virtual ICollection<Subject> Subjects { get; set; } = new List<Subject>();
}
