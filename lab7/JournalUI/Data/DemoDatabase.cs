using JournalUI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;

namespace JournalUI.Data;

// З’єднання залишається відкритим, доки живе застосунок. Демобаза зникає після виходу.
internal sealed class DemoDatabase : IDisposable
{
    private readonly SqliteConnection keepAlive = new(JournalSetup.DemoConnection);
    private readonly Lazy<Task> initialize;

    public DemoDatabase(IDbContextFactory<StudentPerformanceContext> factory)
    {
        initialize = new Lazy<Task>(async () =>
        {
            await keepAlive.OpenAsync();
            await using var db = await factory.CreateDbContextAsync();
            if (!db.Database.IsSqlite()) throw new InvalidOperationException("Демо потребує SQLite.");
            await db.Database.EnsureCreatedAsync();
            await SeedAsync(db);
        });
    }

    public Task InitializeAsync() => initialize.Value;
    public void Dispose() => keepAlive.Dispose();

    private static async Task SeedAsync(StudentPerformanceContext db)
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
}
