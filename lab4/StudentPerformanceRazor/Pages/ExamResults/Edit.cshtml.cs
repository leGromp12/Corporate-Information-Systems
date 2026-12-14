using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentPerformanceRazor.Contracts;
using StudentPerformanceRazor.Services;

namespace StudentPerformanceRazor.Pages.ExamResults;

public class EditModel(JournalApi api) : PageModel
{
    [BindProperty]
    public ExamResultDto Input { get; set; } = new();
    public SelectList Students { get; private set; } = null!;
    public SelectList Subjects { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var current = await api.GetAsync<ExamResultDto>("examresults", id);
        if (current == null) return NotFound();
        Input = current;
        await LoadListsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (ModelState.IsValid)
        {
            var error = await api.UpdateAsync("examresults", id, Input);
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
        Students = new SelectList(await api.ListAsync<StudentDto>("students"), "Id", "FullName");
        Subjects = new SelectList(await api.ListAsync<SubjectDto>("subjects"), "Id", "SubjectName");
    }
}
