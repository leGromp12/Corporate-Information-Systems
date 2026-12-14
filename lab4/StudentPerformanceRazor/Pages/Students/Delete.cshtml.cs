using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentPerformanceRazor.Contracts;
using StudentPerformanceRazor.Services;

namespace StudentPerformanceRazor.Pages.Students;

public class DeleteModel(JournalApi api) : PageModel
{
    public StudentDto Item { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var current = await api.GetAsync<StudentDto>("students", id);
        if (current == null) return NotFound();
        Item = current;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var error = await api.DeleteAsync("students", id);
        if (error == null)
        {
            TempData["Success"] = "Запис видалено.";
            return RedirectToPage("./Index");
        }
        ModelState.AddModelError("", error);
        return await OnGetAsync(id);
    }
}
