using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentPerformanceMVC.Data;
using StudentPerformanceMVC.Models;

namespace StudentPerformanceMVC.Controllers;

[AutoValidateAntiforgeryToken]
public class ExamResultsController(StudentPerformanceContext db) : Controller
{
    private IQueryable<ExamResult> Records() => db.ExamResults.AsNoTracking().Include(x => x.Student).Include(x => x.Subject).ThenInclude(p => p.Teacher);

    public async Task<IActionResult> Index()
    {
        var rows = await Records().OrderBy(x => x.Student.LastName).ThenBy(x => x.Student.FirstName).ThenBy(x => x.ExamDate).ToListAsync();
        return View(rows);
    }

    public async Task<IActionResult> Details(int id)
    {
        var item = await Records().FirstOrDefaultAsync(x => x.ExamResultID == id);
        if (item == null) return NotFound();
        return View(item);
    }

    public async Task<IActionResult> Create()
    {
        await LoadLists();
        return View(new ExamResult() { ExamDate = DateOnly.FromDateTime(DateTime.Today) });
    }

    [HttpPost, ActionName("Create")]
    public Task<IActionResult> CreatePost() => SaveForm(new ExamResult(), true);

    public async Task<IActionResult> Edit(int id)
    {
        var item = await db.ExamResults.FindAsync(id);
        if (item == null) return NotFound();
        await LoadLists();
        return View(item);
    }

    [HttpPost, ActionName("Edit")]
    public async Task<IActionResult> EditPost(int id)
    {
        var item = await db.ExamResults.FindAsync(id);
        if (item == null) return NotFound();
        return await SaveForm(item, false);
    }

    private async Task<IActionResult> SaveForm(ExamResult item, bool create)
    {
        // Беремо з форми лише дозволені поля. Первинний ключ не змінюємо.
        await TryUpdateModelAsync(item, "",
            x => x.StudentID, x => x.SubjectID, x => x.ExamDate, x => x.Grade);
        if (item.StudentID > 0 && !await db.Students.AnyAsync(x => x.StudentID == item.StudentID))
            ModelState.AddModelError("StudentID", "Запис більше не існує. Виберіть інший.");
        if (item.SubjectID > 0 && !await db.Subjects.AnyAsync(x => x.SubjectID == item.SubjectID))
            ModelState.AddModelError("SubjectID", "Запис більше не існує. Виберіть інший.");
        if (item.ExamDate == default)
            ModelState.AddModelError("ExamDate", "Вкажіть дату іспиту.");

        if (ModelState.IsValid)
        {
            if (create) db.ExamResults.Add(item);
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
        var item = await Records().FirstOrDefaultAsync(x => x.ExamResultID == id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await db.ExamResults.FindAsync(id);
        if (item == null) return NotFound();

        try
        {
            db.ExamResults.Remove(item);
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
        ViewBag.Students = new SelectList(
            await db.Students.AsNoTracking().OrderBy(x => x.LastName).ThenBy(x => x.FirstName).ToListAsync(),
            "StudentID", "FullName");
        ViewBag.Subjects = new SelectList(
            await db.Subjects.AsNoTracking().OrderBy(x => x.SubjectName).ToListAsync(),
            "SubjectID", "SubjectName");
    }
}
