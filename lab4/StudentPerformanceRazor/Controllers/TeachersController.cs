using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentPerformanceRazor.Contracts;
using StudentPerformanceRazor.Data;
using StudentPerformanceRazor.Models;

namespace StudentPerformanceRazor.Controllers;

[ApiController]
[Route("api/teachers")]
public class TeachersController(StudentPerformanceContext db) : ControllerBase
{
    private IQueryable<Teacher> ReadQuery() => db.Teachers.AsNoTracking();

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var rows = await ReadQuery().OrderBy(x => x.LastName).ThenBy(x => x.FirstName).ThenBy(x => x.TeacherID).ToListAsync();
        return Ok(rows.Select(TeacherDto.From).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var row = await ReadQuery().SingleOrDefaultAsync(x => x.TeacherID == id);
        if (row == null) return NotFound();
        return Ok(TeacherDto.From(row));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] TeacherDto input)
    {
        var row = new Teacher();
        input.ApplyTo(row);
        db.Teachers.Add(row);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict(new { message = "Не вдалося додати запис. Перевірте дані та обмеження таблиці." });
        }

        var saved = await ReadQuery().SingleAsync(x => x.TeacherID == row.TeacherID);
        return CreatedAtAction(nameof(GetById), new { id = row.TeacherID }, TeacherDto.From(saved));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] TeacherDto input)
    {
        if (input.Id != 0 && input.Id != id)
            return BadRequest(new { message = "Ідентифікатор запису не збігається з адресою." });
        var row = await db.Teachers.FindAsync(id);
        if (row == null) return NotFound();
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
        var row = await db.Teachers.FindAsync(id);
        if (row == null) return NotFound();
        if (await db.Subjects.AnyAsync(x => x.TeacherID == id))
            return Conflict(new { message = "Спершу призначте іншого викладача для пов’язаних предметів." });
        db.Teachers.Remove(row);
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
