using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentPerformanceRazor.Contracts;
using StudentPerformanceRazor.Data;
using StudentPerformanceRazor.Models;

namespace StudentPerformanceRazor.Controllers;

[ApiController]
[Route("api/examresults")]
public class ExamResultsController(StudentPerformanceContext db) : ControllerBase
{
    private IQueryable<ExamResult> ReadQuery() => db.ExamResults.AsNoTracking().Include(x => x.Student).Include(x => x.Subject);

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var rows = await ReadQuery().OrderBy(x => x.Student.LastName).ThenBy(x => x.Student.FirstName).ThenBy(x => x.ExamDate).ThenBy(x => x.ExamResultID).ToListAsync();
        return Ok(rows.Select(ExamResultDto.From).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var row = await ReadQuery().SingleOrDefaultAsync(x => x.ExamResultID == id);
        if (row == null) return NotFound();
        return Ok(ExamResultDto.From(row));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ExamResultDto input)
    {
        if (!await db.Students.AnyAsync(x => x.StudentID == input.StudentID))
            return BadRequest(new { message = "Пов’язаний запис не знайдено. Оновіть список і виберіть інше значення." });
        if (!await db.Subjects.AnyAsync(x => x.SubjectID == input.SubjectID))
            return BadRequest(new { message = "Пов’язаний запис не знайдено. Оновіть список і виберіть інше значення." });
        var row = new ExamResult();
        input.ApplyTo(row);
        db.ExamResults.Add(row);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict(new { message = "Не вдалося додати запис. Перевірте дані та обмеження таблиці." });
        }

        var saved = await ReadQuery().SingleAsync(x => x.ExamResultID == row.ExamResultID);
        return CreatedAtAction(nameof(GetById), new { id = row.ExamResultID }, ExamResultDto.From(saved));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] ExamResultDto input)
    {
        if (input.Id != 0 && input.Id != id)
            return BadRequest(new { message = "Ідентифікатор запису не збігається з адресою." });
        var row = await db.ExamResults.FindAsync(id);
        if (row == null) return NotFound();
        if (!await db.Students.AnyAsync(x => x.StudentID == input.StudentID))
            return BadRequest(new { message = "Пов’язаний запис не знайдено. Оновіть список і виберіть інше значення." });
        if (!await db.Subjects.AnyAsync(x => x.SubjectID == input.SubjectID))
            return BadRequest(new { message = "Пов’язаний запис не знайдено. Оновіть список і виберіть інше значення." });
        input.ApplyTo(row);
        try
        {
            await db.SaveChangesAsync();
            return NoContent();
        }
        catch (DbUpdateConcurrencyException) { return NotFound(); }
        catch (DbUpdateException)
        {
            return Conflict(new { message = "Не вдалося оновити запис. Перевірте дані та зв’язки." });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var row = await db.ExamResults.FindAsync(id);
        if (row == null) return NotFound();
        db.ExamResults.Remove(row);
        try
        {
            await db.SaveChangesAsync();
            return NoContent();
        }
        catch (DbUpdateConcurrencyException) { return NotFound(); }
        catch (DbUpdateException)
        {
            return Conflict(new { message = "Видалення неможливе. Перевірте пов’язані записи." });
        }
    }
}
