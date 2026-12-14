using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentPerformanceRazor.Contracts;
using StudentPerformanceRazor.Services;

namespace StudentPerformanceRazor.Pages.Teachers;

public class DetailsModel(JournalApi api) : PageModel
{
    public TeacherDto Item { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var current = await api.GetAsync<TeacherDto>("teachers", id);
        if (current == null) return NotFound();
        Item = current;
        return Page();
    }
}
