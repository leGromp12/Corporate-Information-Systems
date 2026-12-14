using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentPerformanceRazor.Contracts;
using StudentPerformanceRazor.Services;

namespace StudentPerformanceRazor.Pages.Subjects;

public class EditModel(JournalApi api) : PageModel
{
    [BindProperty]
    public SubjectDto Input { get; set; } = new();
    public SelectList Teachers { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var current = await api.GetAsync<SubjectDto>("subjects", id);
        if (current == null) return NotFound();
        Input = current;
        await LoadListsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (ModelState.IsValid)
        {
            var error = await api.UpdateAsync("subjects", id, Input);
            if (error == null)
            {
                TempData["Success"] = "Зміни збережено.";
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
