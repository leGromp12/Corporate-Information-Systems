using System;
using System.Collections.Generic;

namespace StudentPerformanceEFApp.Models;

public partial class ExamResult
{
    public int ExamResultId { get; set; }

    public int StudentId { get; set; }

    public int SubjectId { get; set; }

    public DateOnly ExamDate { get; set; }

    public int Grade { get; set; }

    public virtual Student Student { get; set; } = null!;
}
