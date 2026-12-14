using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentPerformanceRazor.Contracts;
using StudentPerformanceRazor.Services;

namespace StudentPerformanceRazor.Pages.Students;

public class EditModel(JournalApi api) : PageModel
{
    [BindProperty]
    public StudentDto Input { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var current = await api.GetAsync<StudentDto>("students", id);
        if (current == null) return NotFound();
        Input = current;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (ModelState.IsValid)
        {
            var error = await api.UpdateAsync("students", id, Input);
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
