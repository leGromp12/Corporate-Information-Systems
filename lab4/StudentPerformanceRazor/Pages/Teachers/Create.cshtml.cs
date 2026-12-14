using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentPerformanceRazor.Contracts;
using StudentPerformanceRazor.Services;

namespace StudentPerformanceRazor.Pages.Teachers;

public class CreateModel(JournalApi api) : PageModel
{
    [BindProperty]
    public TeacherDto Input { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (ModelState.IsValid)
        {
            var error = await api.CreateAsync("teachers", Input);
            if (error == null)
            {
                TempData["Success"] = "Запис додано.";
                return RedirectToPage("./Index");
            }
            ModelState.AddModelError("", error);
        }

        return Page();
    }
}
