using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentPerformanceRazor.Contracts;
using StudentPerformanceRazor.Services;

namespace StudentPerformanceRazor.Pages.Teachers;

public class DeleteModel(JournalApi api) : PageModel
{
    public TeacherDto Item { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var current = await api.GetAsync<TeacherDto>("teachers", id);
        if (current == null) return NotFound();
        Item = current;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var error = await api.DeleteAsync("teachers", id);
        if (error == null)
        {
            TempData["Success"] = "Запис видалено.";
            return RedirectToPage("./Index");
        }
        ModelState.AddModelError("", error);
        return await OnGetAsync(id);
    }
}
