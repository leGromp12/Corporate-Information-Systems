using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentPerformanceRazor.Contracts;
using StudentPerformanceRazor.Services;

namespace StudentPerformanceRazor.Pages.Subjects;

public class DetailsModel(JournalApi api) : PageModel
{
    public SubjectDto Item { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var current = await api.GetAsync<SubjectDto>("subjects", id);
        if (current == null) return NotFound();
        Item = current;
        return Page();
    }
}
