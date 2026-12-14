using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentPerformanceRazor.Contracts;
using StudentPerformanceRazor.Services;

namespace StudentPerformanceRazor.Pages.Students;

public class CreateModel(JournalApi api) : PageModel
{
    [BindProperty]
    public StudentDto Input { get; set; } = new();

    public void OnGet() => Input.ScholarshipAmount = 0;

    public async Task<IActionResult> OnPostAsync()
    {
        if (ModelState.IsValid)
        {
            var error = await api.CreateAsync("students", Input);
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
