using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentPerformanceRazor.Contracts;
using StudentPerformanceRazor.Services;

namespace StudentPerformanceRazor.Pages.Students;

public class IndexModel(JournalApi api) : PageModel
{
    public List<StudentDto> Rows { get; private set; } = new();

    public async Task OnGetAsync()
    {
        Rows = await api.ListAsync<StudentDto>("students");
    }
}
