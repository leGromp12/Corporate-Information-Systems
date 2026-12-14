using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentPerformanceRazor.Data;
using StudentPerformanceRazor.Contracts;

namespace StudentPerformanceRazor.Controllers;

// Зведення за варіантом № 11. Окрема таблиця для нього не потрібна.
[ApiController]
[Route("api/performance")]
public class PerformanceController(StudentPerformanceContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var exams = await db.ExamResults.AsNoTracking()
            .Include(e => e.Student)
            .Include(e => e.Subject).ThenInclude(p => p.Teacher)
            .OrderBy(e => e.Student.LastName).ThenBy(e => e.Student.FirstName)
            .ThenBy(e => e.ExamDate).ThenBy(e => e.ExamResultID)
            .ToListAsync();

        return Ok(exams.Select(e => new PerformanceDto
        {
            ExamId = e.ExamResultID,
            StudentId = e.StudentID,
            StudentName = e.Student.FullName,
            BirthDate = e.Student.BirthDate,
            Phone = e.Student.Phone,
            Address = e.Student.Address,
            ScholarshipAmount = e.Student.ScholarshipAmount,
            SubjectName = e.Subject.SubjectName,
            TeacherName = e.Subject.Teacher.FullName,
            ExamDate = e.ExamDate,
            Grade = e.Grade
        }).ToList());
    }
}
