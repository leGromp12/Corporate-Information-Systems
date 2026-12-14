using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentPerformanceMVC.Data;
using StudentPerformanceMVC.Models;

namespace StudentPerformanceMVC.Controllers;

[AutoValidateAntiforgeryToken]
public class SubjectsController(StudentPerformanceContext db) : Controller
{
    private IQueryable<Subject> Records() => db.Subjects.AsNoTracking().Include(x => x.Teacher);

    public async Task<IActionResult> Index()
    {
        var rows = await Records().OrderBy(x => x.SubjectName).ToListAsync();
        return View(rows);
    }

    public async Task<IActionResult> Details(int id)
    {
        var item = await Records().FirstOrDefaultAsync(x => x.SubjectID == id);
        if (item == null) return NotFound();
        return View(item);
    }

    public async Task<IActionResult> Create()
    {
        await LoadLists();
        return View(new Subject());
    }

    [HttpPost, ActionName("Create")]
    public Task<IActionResult> CreatePost() => SaveForm(new Subject(), true);

    public async Task<IActionResult> Edit(int id)
    {
        var item = await db.Subjects.FindAsync(id);
        if (item == null) return NotFound();
        await LoadLists();
        return View(item);
    }

    [HttpPost, ActionName("Edit")]
    public async Task<IActionResult> EditPost(int id)
    {
        var item = await db.Subjects.FindAsync(id);
        if (item == null) return NotFound();
        return await SaveForm(item, false);
    }

    private async Task<IActionResult> SaveForm(Subject item, bool create)
    {
        // Беремо з форми лише дозволені поля. Первинний ключ не змінюємо.
        await TryUpdateModelAsync(item, "",
            x => x.SubjectName, x => x.TeacherID);
        if (item.TeacherID > 0 && !await db.Teachers.AnyAsync(x => x.TeacherID == item.TeacherID))
            ModelState.AddModelError("TeacherID", "Запис більше не існує. Виберіть інший.");

        if (ModelState.IsValid)
        {
            if (create) db.Subjects.Add(item);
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
        await LoadLists();
        return View(create ? "Create" : "Edit", item);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var item = await Records().FirstOrDefaultAsync(x => x.SubjectID == id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await db.Subjects.FindAsync(id);
        if (item == null) return NotFound();
        if (await db.ExamResults.AnyAsync(x => x.SubjectID == id))
        {
            TempData["Error"] = "Неможливо видалити предмет, поки є результати іспитів із нього.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            db.Subjects.Remove(item);
            await db.SaveChangesAsync();
            TempData["Success"] = "Запис видалено.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Видалення не виконано. Перевірте зв’язки запису.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadLists()
    {
        ViewBag.Teachers = new SelectList(
            await db.Teachers.AsNoTracking().OrderBy(x => x.LastName).ThenBy(x => x.FirstName).ToListAsync(),
            "TeacherID", "FullName");
    }
}
