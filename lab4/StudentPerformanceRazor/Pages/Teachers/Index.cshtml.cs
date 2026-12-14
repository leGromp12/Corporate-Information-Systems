using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentPerformanceRazor.Contracts;
using StudentPerformanceRazor.Services;

namespace StudentPerformanceRazor.Pages.Teachers;

public class IndexModel(JournalApi api) : PageModel
{
    public List<TeacherDto> Rows { get; private set; } = new();

    public async Task OnGetAsync()
    {
        Rows = await api.ListAsync<TeacherDto>("teachers");
    }
}
