using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentPerformanceRazor.Contracts;
using StudentPerformanceRazor.Data;
using StudentPerformanceRazor.Models;

namespace StudentPerformanceRazor.Controllers;

[ApiController]
[Route("api/students")]
public class StudentsController(StudentPerformanceContext db) : ControllerBase
{
    private IQueryable<Student> ReadQuery() => db.Students.AsNoTracking();

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var rows = await ReadQuery().OrderBy(x => x.LastName).ThenBy(x => x.FirstName).ThenBy(x => x.StudentID).ToListAsync();
        return Ok(rows.Select(StudentDto.From).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var row = await ReadQuery().SingleOrDefaultAsync(x => x.StudentID == id);
        if (row == null) return NotFound();
        return Ok(StudentDto.From(row));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] StudentDto input)
    {
        var row = new Student();
        input.ApplyTo(row);
        db.Students.Add(row);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict(new { message = "Не вдалося додати запис. Перевірте дані та обмеження таблиці." });
        }

        var saved = await ReadQuery().SingleAsync(x => x.StudentID == row.StudentID);
        return CreatedAtAction(nameof(GetById), new { id = row.StudentID }, StudentDto.From(saved));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] StudentDto input)
    {
        if (input.Id != 0 && input.Id != id)
            return BadRequest(new { message = "Ідентифікатор запису не збігається з адресою." });
        var row = await db.Students.FindAsync(id);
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
        var row = await db.Students.FindAsync(id);
        if (row == null) return NotFound();
        if (await db.ExamResults.AnyAsync(x => x.StudentID == id))
            return Conflict(new { message = "Спершу видаліть результати іспитів цього студента." });
        db.Students.Remove(row);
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
