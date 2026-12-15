using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using StudentPerformanceSignalR;
using StudentPerformanceSignalR.Data;
using StudentPerformanceSignalR.Models;

// Єдиний провайдер для цієї програми — SQLite в оперативній пам’яті.
// Вона не читає рядок підключення з основного застосунку.
bool demo = args.Contains("--demo");
var root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,
    "..", "..", "..", "..", "StudentPerformanceSignalR", "wwwroot"));
var builder = WebApplication.CreateBuilder(new WebApplicationOptions {
    Args = Array.Empty<string>(), WebRootPath = root
});
builder.WebHost.UseUrls(demo ? "http://localhost:5187" : "http://127.0.0.1:0");
builder.Logging.SetMinimumLevel(demo ? LogLevel.Warning : LogLevel.Critical);
const string sqlite = "Data Source=Lab6;Mode=Memory;Cache=Shared;Foreign Keys=True;Pooling=False";
await using var keepAlive = new SqliteConnection(sqlite);
await keepAlive.OpenAsync();
builder.Services.AddJournal(options => options.UseSqlite(sqlite));
await using var app = builder.Build();
app.MapJournal();
var factory = app.Services.GetRequiredService<IDbContextFactory<StudentPerformanceContext>>();
await using (var db = await factory.CreateDbContextAsync())
{
    await db.Database.EnsureCreatedAsync();
    if (demo) await SeedAsync(db);
}

if (demo)
{
    Console.WriteLine("Демо з навчальними записами. Відкрийте http://localhost:5187 у двох вкладках.");
    await app.RunAsync();
}
else
{
    await app.StartAsync();
    try { await Checks.RunAsync(app.Urls.Single() + "/hubs/journal"); }
    finally { await app.StopAsync(); }
}

static async Task SeedAsync(StudentPerformanceContext db)
{
    var teachers = new[] {
        new Teacher { LastName = "Іваненко", FirstName = "Олександр", MiddleName = "Петрович" },
        new Teacher { LastName = "Ковальчук", FirstName = "Марія", MiddleName = "Іванівна" }
    };
    var titles = new[] { "Бази даних", "Комп’ютерні мережі", "Інформаційні системи", "Програмування" };
    var subjects = titles.Select((title, i) => new Subject {
        SubjectName = title, Teacher = teachers[i / 2]
    }).ToArray();
    var names = new[] { "Бондаренко Ірина Василівна", "Козак Богдан Іванович", "Кравчук Дмитро Андрійович",
        "Лисенко Софія Петрівна", "Мельник Олена Ігорівна", "Петренко Андрій Олегович",
        "Романюк Катерина Олександрівна", "Савчук Владислав Михайлович",
        "Ткачук Анна Романівна", "Шевченко Максим Сергійович" };
    int[] grades = [74, 80, 69, 86, 78, 92, 94, 71, 89, 95];
    for (int i = 0; i < names.Length; i++)
    {
        var parts = names[i].Split(' ');
        var student = new Student {
            LastName = parts[0], FirstName = parts[1], MiddleName = parts[2],
            Address = $"м. Чернівці, вул. Навчальна, {i + 1}", Phone = $"+3800000000{i:00}",
            BirthDate = new DateOnly(2004 + i % 2, i + 1, 10 + i),
            ScholarshipAmount = grades[i] >= 90 ? 2900 : grades[i] >= 85 ? 2000 : 0
        };
        db.ExamResults.Add(new ExamResult { Student = student, Subject = subjects[i % 4],
            Grade = grades[i], ExamDate = new DateOnly(2026, 6, 10 + i % 4 * 4) });
        if (i % 2 == 0)
            db.ExamResults.Add(new ExamResult { Student = student, Subject = subjects[3],
                Grade = grades[i] + 2, ExamDate = new DateOnly(2026, 6, 22) });
    }
    await db.SaveChangesAsync();
}
