using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentPerformanceRazor.Contracts;
using StudentPerformanceRazor.Services;

namespace StudentPerformanceRazor.Pages.Subjects;

public class CreateModel(JournalApi api) : PageModel
{
    [BindProperty]
    public SubjectDto Input { get; set; } = new();
    public SelectList Teachers { get; private set; } = null!;

    public async Task OnGetAsync()
    {
        await LoadListsAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (ModelState.IsValid)
        {
            var error = await api.CreateAsync("subjects", Input);
            if (error == null)
            {
                TempData["Success"] = "Запис додано.";
                return RedirectToPage("./Index");
            }
            ModelState.AddModelError("", error);
        }
        await LoadListsAsync();
        return Page();
    }

    private async Task LoadListsAsync()
    {
        Teachers = new SelectList(await api.ListAsync<TeacherDto>("teachers"), "Id", "FullName");
    }
}
