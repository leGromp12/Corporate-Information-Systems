using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentPerformanceMVC.Data;

namespace StudentPerformanceMVC.Controllers;

public class HomeController(StudentPerformanceContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        // Один рядок відповідає одному іспиту. Include завантажує пов'язані дані.
        var results = await db.ExamResults.AsNoTracking()
            .Include(e => e.Student)
            .Include(e => e.Subject).ThenInclude(s => s.Teacher)
            .OrderBy(e => e.Student.LastName).ThenBy(e => e.Student.FirstName)
            .ThenBy(e => e.ExamDate)
            .ToListAsync();
        return View(results);
    }
}
