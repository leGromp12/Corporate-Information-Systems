using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentPerformanceRazor.Contracts;
using StudentPerformanceRazor.Data;
using StudentPerformanceRazor.Models;

namespace StudentPerformanceRazor.Controllers;

[ApiController]
[Route("api/subjects")]
public class SubjectsController(StudentPerformanceContext db) : ControllerBase
{
    private IQueryable<Subject> ReadQuery() => db.Subjects.AsNoTracking().Include(x => x.Teacher);

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var rows = await ReadQuery().OrderBy(x => x.SubjectName).ThenBy(x => x.SubjectID).ToListAsync();
        return Ok(rows.Select(SubjectDto.From).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var row = await ReadQuery().SingleOrDefaultAsync(x => x.SubjectID == id);
        if (row == null) return NotFound();
        return Ok(SubjectDto.From(row));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SubjectDto input)
    {
        if (!await db.Teachers.AnyAsync(x => x.TeacherID == input.TeacherID))
            return BadRequest(new { message = "Пов’язаний запис не знайдено. Оновіть список і виберіть інше значення." });
        var row = new Subject();
        input.ApplyTo(row);
        db.Subjects.Add(row);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict(new { message = "Не вдалося додати запис. Перевірте дані та обмеження таблиці." });
        }

        var saved = await ReadQuery().SingleAsync(x => x.SubjectID == row.SubjectID);
        return CreatedAtAction(nameof(GetById), new { id = row.SubjectID }, SubjectDto.From(saved));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] SubjectDto input)
    {
        if (input.Id != 0 && input.Id != id)
            return BadRequest(new { message = "Ідентифікатор запису не збігається з адресою." });
        var row = await db.Subjects.FindAsync(id);
        if (row == null) return NotFound();
        if (!await db.Teachers.AnyAsync(x => x.TeacherID == input.TeacherID))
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
        var row = await db.Subjects.FindAsync(id);
        if (row == null) return NotFound();
        if (await db.ExamResults.AnyAsync(x => x.SubjectID == id))
            return Conflict(new { message = "Є результати іспитів із цього предмета. Видалення заблоковано." });
        db.Subjects.Remove(row);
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
