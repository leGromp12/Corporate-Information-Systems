using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentPerformanceRazor.Contracts;
using StudentPerformanceRazor.Services;

namespace StudentPerformanceRazor.Pages.Teachers;

public class EditModel(JournalApi api) : PageModel
{
    [BindProperty]
    public TeacherDto Input { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var current = await api.GetAsync<TeacherDto>("teachers", id);
        if (current == null) return NotFound();
        Input = current;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (ModelState.IsValid)
        {
            var error = await api.UpdateAsync("teachers", id, Input);
            if (error == null)
            {
                TempData["Success"] = "Зміни збережено.";
                return RedirectToPage("./Index");
            }
            ModelState.AddModelError("", error);
        }

        return Page();
    }
}
