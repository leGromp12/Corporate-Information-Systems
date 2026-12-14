using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentPerformanceRazor.Contracts;
using StudentPerformanceRazor.Services;

namespace StudentPerformanceRazor.Pages.ExamResults;

public class CreateModel(JournalApi api) : PageModel
{
    [BindProperty]
    public ExamResultDto Input { get; set; } = new();
    public SelectList Students { get; private set; } = null!;
    public SelectList Subjects { get; private set; } = null!;

    public async Task OnGetAsync()
    {
        Input.ExamDate = DateOnly.FromDateTime(DateTime.Today);
        await LoadListsAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (ModelState.IsValid)
        {
            var error = await api.CreateAsync("examresults", Input);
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
        Students = new SelectList(await api.ListAsync<StudentDto>("students"), "Id", "FullName");
        Subjects = new SelectList(await api.ListAsync<SubjectDto>("subjects"), "Id", "SubjectName");
    }
}
