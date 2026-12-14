using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentPerformanceRazor.Contracts;
using StudentPerformanceRazor.Services;

namespace StudentPerformanceRazor.Pages.ExamResults;

public class DetailsModel(JournalApi api) : PageModel
{
    public ExamResultDto Item { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var current = await api.GetAsync<ExamResultDto>("examresults", id);
        if (current == null) return NotFound();
        Item = current;
        return Page();
    }
}
