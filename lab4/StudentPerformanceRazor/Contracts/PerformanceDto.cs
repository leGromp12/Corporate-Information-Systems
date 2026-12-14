namespace StudentPerformanceRazor.Contracts;

public class PerformanceDto
{
    public int ExamId { get; set; }
    public int StudentId { get; set; }
    public string StudentName { get; set; } = "";
    public DateOnly BirthDate { get; set; }
    public string Phone { get; set; } = "";
    public string Address { get; set; } = "";
    public decimal ScholarshipAmount { get; set; }
    public string SubjectName { get; set; } = "";
    public string TeacherName { get; set; } = "";
    public DateOnly ExamDate { get; set; }
    public int Grade { get; set; }
}
