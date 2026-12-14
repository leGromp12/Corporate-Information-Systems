using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentPerformanceMVC.Data;
using StudentPerformanceMVC.Models;

namespace StudentPerformanceMVC.Controllers;

[AutoValidateAntiforgeryToken]
public class TeachersController(StudentPerformanceContext db) : Controller
{
    private IQueryable<Teacher> Records() => db.Teachers.AsNoTracking();

    public async Task<IActionResult> Index()
    {
        var rows = await Records().OrderBy(x => x.LastName).ThenBy(x => x.FirstName).ToListAsync();
        return View(rows);
    }

    public async Task<IActionResult> Details(int id)
    {
        var item = await Records().FirstOrDefaultAsync(x => x.TeacherID == id);
        if (item == null) return NotFound();
        return View(item);
    }

    public IActionResult Create()
    {
        
        return View(new Teacher());
    }

    [HttpPost, ActionName("Create")]
    public Task<IActionResult> CreatePost() => SaveForm(new Teacher(), true);

    public async Task<IActionResult> Edit(int id)
    {
        var item = await db.Teachers.FindAsync(id);
        if (item == null) return NotFound();
        
        return View(item);
    }

    [HttpPost, ActionName("Edit")]
    public async Task<IActionResult> EditPost(int id)
    {
        var item = await db.Teachers.FindAsync(id);
        if (item == null) return NotFound();
        return await SaveForm(item, false);
    }

    private async Task<IActionResult> SaveForm(Teacher item, bool create)
    {
        // Беремо з форми лише дозволені поля. Первинний ключ не змінюємо.
        await TryUpdateModelAsync(item, "",
            x => x.LastName, x => x.FirstName, x => x.MiddleName);

        if (ModelState.IsValid)
        {
            if (create) db.Teachers.Add(item);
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
        var item = await Records().FirstOrDefaultAsync(x => x.TeacherID == id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await db.Teachers.FindAsync(id);
        if (item == null) return NotFound();
        if (await db.Subjects.AnyAsync(x => x.TeacherID == id))
        {
            TempData["Error"] = "Неможливо видалити викладача, поки за ним закріплено предмети.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            db.Teachers.Remove(item);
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
