using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentPerformanceMVC.Data;
using StudentPerformanceMVC.Models;

namespace StudentPerformanceMVC.Controllers;

[AutoValidateAntiforgeryToken]
public class StudentsController(StudentPerformanceContext db) : Controller
{
    private IQueryable<Student> Records() => db.Students.AsNoTracking();

    public async Task<IActionResult> Index()
    {
        var rows = await Records().OrderBy(x => x.LastName).ThenBy(x => x.FirstName).ToListAsync();
        return View(rows);
    }

    public async Task<IActionResult> Details(int id)
    {
        var item = await Records().FirstOrDefaultAsync(x => x.StudentID == id);
        if (item == null) return NotFound();
        return View(item);
    }

    public IActionResult Create()
    {
        
        return View(new Student() { BirthDate = new DateOnly(2005, 1, 1) });
    }

    [HttpPost, ActionName("Create")]
    public Task<IActionResult> CreatePost() => SaveForm(new Student(), true);

    public async Task<IActionResult> Edit(int id)
    {
        var item = await db.Students.FindAsync(id);
        if (item == null) return NotFound();
        
        return View(item);
    }

    [HttpPost, ActionName("Edit")]
    public async Task<IActionResult> EditPost(int id)
    {
        var item = await db.Students.FindAsync(id);
        if (item == null) return NotFound();
        return await SaveForm(item, false);
    }

    private async Task<IActionResult> SaveForm(Student item, bool create)
    {
        // Беремо з форми лише дозволені поля. Первинний ключ не змінюємо.
        await TryUpdateModelAsync(item, "",
            x => x.LastName, x => x.FirstName, x => x.MiddleName, x => x.Address, x => x.Phone, x => x.BirthDate, x => x.ScholarshipAmount);
        if (item.BirthDate > DateOnly.FromDateTime(DateTime.Today) || item.BirthDate == default)
            ModelState.AddModelError("BirthDate", "Перевірте дату народження.");
        if (decimal.Round(item.ScholarshipAmount, 2) != item.ScholarshipAmount)
            ModelState.AddModelError("ScholarshipAmount", "Допустимо до двох знаків після коми.");

        if (ModelState.IsValid)
        {
            if (create) db.Students.Add(item);
            try
            {
                await db.SaveChangesAsync();
                TempData["Success"] = create ? "Запис додано." : "Зміни збережено.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "Не вдалося зберегти запис. Перевірте значення та зв’язки з іншими таблицями.");
            }
        }
        
        return View(create ? "Create" : "Edit", item);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var item = await Records().FirstOrDefaultAsync(x => x.StudentID == id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await db.Students.FindAsync(id);
        if (item == null) return NotFound();
        if (await db.ExamResults.AnyAsync(x => x.StudentID == id))
        {
            TempData["Error"] = "Неможливо видалити студента, поки є результати його іспитів.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            db.Students.Remove(item);
            await db.SaveChangesAsync();
            TempData["Success"] = "Запис видалено.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Видалення не виконано. Перевірте зв’язки запису.";
        }
        return RedirectToAction(nameof(Index));
    }
}
