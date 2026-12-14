using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentPerformanceRazor.Contracts;
using StudentPerformanceRazor.Services;

namespace StudentPerformanceRazor.Pages.Subjects;

public class DeleteModel(JournalApi api) : PageModel
{
    public SubjectDto Item { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var current = await api.GetAsync<SubjectDto>("subjects", id);
        if (current == null) return NotFound();
        Item = current;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var error = await api.DeleteAsync("subjects", id);
        if (error == null)
        {
            TempData["Success"] = "Запис видалено.";
            return RedirectToPage("./Index");
        }
        ModelState.AddModelError("", error);
        return await OnGetAsync(id);
    }
}
