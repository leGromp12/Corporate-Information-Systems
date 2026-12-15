using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using StudentPerformanceBlazor.Components.Shared;
using System.ComponentModel.DataAnnotations;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using StudentPerformanceBlazor.Data;
using StudentPerformanceBlazor.Forms;
using StudentPerformanceBlazor.Services;

// Тест має власну базу, яка існує тільки під час виконання цієї програми.
// Конфігурацію SQLEXPRESS з вебзастосунку тут не читаємо.
await using var connection = new SqliteConnection("Data Source=:memory:;Foreign Keys=True");
await connection.OpenAsync();
var options = new DbContextOptionsBuilder<StudentPerformanceContext>()
    .UseSqlite(connection).Options;
var factory = new TestFactory(options);
await using (var db = factory.CreateDbContext())
{
    await db.Database.EnsureCreatedAsync();
}

var journal = new JournalService(factory);
int passed = 0;
void Check(bool condition, string description)
{
    if (!condition) throw new InvalidOperationException("Помилка: " + description);
    passed++;
    Console.WriteLine($"[OK] {description}");
}

async Task ExpectRejection(Func<Task> operation, string description)
{
    try { await operation(); }
    catch (ValidationException)
    {
        Check(true, description);
        return;
    }
    throw new InvalidOperationException("Очікувалося відхилення: " + description);
}

var teacher = new TeacherForm { FirstName = "Іван", LastName = "Тестовий" };
var student = new StudentForm
{
    LastName = "Тестова", FirstName = "Анна", Address = "Чернівці, вул. Тестова, 1",
    Phone = "+380000000000", BirthDate = new DateOnly(2005, 3, 12), ScholarshipAmount = 2000m
};
teacher.Id = await journal.SaveTeacherAsync(teacher);
student.Id = await journal.SaveStudentAsync(student);
var subject = new SubjectForm { SubjectName = "Тест Blazor", TeacherID = teacher.Id };
subject.Id = await journal.SaveSubjectAsync(subject);
var exam = new ExamResultForm
{
    StudentID = student.Id, SubjectID = subject.Id,
    ExamDate = new DateOnly(2026, 6, 25), Grade = 85
};
exam.Id = await journal.SaveExamResultAsync(exam);
Check(teacher.Id > 0 && student.Id > 0 && subject.Id > 0 && exam.Id > 0,
    "Створення записів у чотирьох таблицях");

var before = (await journal.GetExamResultsAsync()).Single();
Check(before.Student.FullName == "Тестова Анна" && before.Subject.Teacher.FullName == "Тестовий Іван"
    && before.Subject.SubjectName == "Тест Blazor" && before.Grade == 85, "Завантаження пов’язаних даних");
var draft = StudentForm.From(before.Student);
draft.FirstName = "Змінено";
Check(before.Student.FirstName == "Анна", "Зміни у формі до збереження не змінюють рядок");

teacher.FirstName = "Петро";
student.ScholarshipAmount = 2900.50m;
subject.SubjectName = "Бази даних";
exam.Grade = 95;
await journal.SaveTeacherAsync(teacher);
await journal.SaveStudentAsync(student);
await journal.SaveSubjectAsync(subject);
await journal.SaveExamResultAsync(exam);
var after = (await journal.GetExamResultsAsync()).Single();
Check(after.Grade == 95 && after.Student.ScholarshipAmount == 2900.50m
    && after.Subject.SubjectName == "Бази даних" && after.Subject.Teacher.FirstName == "Петро",
    "Редагування даних без дублювання записів");


// Створюємо HTML справжнього компонента Blazor з тестовими даними.
var services = new ServiceCollection();
services.AddLogging();
services.AddSingleton(journal);
await using (var provider = services.BuildServiceProvider())
await using (var renderer = new HtmlRenderer(provider, provider.GetRequiredService<ILoggerFactory>()))
{
    var html = await renderer.Dispatcher.InvokeAsync(async () =>
    {
        var parameters = ParameterView.FromDictionary(new Dictionary<string, object?> { ["Summary"] = true });
        var component = await renderer.RenderComponentAsync<ExamJournal>(parameters);
        return System.Net.WebUtility.HtmlDecode(component.ToHtmlString());
    });
    Check(html.Contains("Тестова Анна") && html.Contains("Тестовий Петро")
        && html.Contains("Бази даних") && html.Contains("95"), "Зведена таблиця в компоненті Blazor");
}

exam.Grade = 101;
await ExpectRejection(() => journal.SaveExamResultAsync(exam), "Оцінка 101 відхиляється");
exam.Grade = 95;
student.ScholarshipAmount = -1;
await ExpectRejection(() => journal.SaveStudentAsync(student), "Від’ємна стипендія відхиляється");
student.ScholarshipAmount = 1500.123m;
await ExpectRejection(() => journal.SaveStudentAsync(student), "Більше двох десяткових знаків відхиляється");
student.ScholarshipAmount = 2000;
student.BirthDate = DateOnly.FromDateTime(DateTime.Today.AddDays(1));
await ExpectRejection(() => journal.SaveStudentAsync(student), "Дата народження в майбутньому відхиляється");
exam.SubjectID = int.MaxValue;
await ExpectRejection(() => journal.SaveExamResultAsync(exam), "Перевірка існування предмета");
await ExpectRejection(() => journal.DeleteTeacherAsync(teacher.Id), "Захист пов’язаного викладача");
await ExpectRejection(() => journal.DeleteStudentAsync(student.Id), "Захист пов’язаного студента");
await ExpectRejection(() => journal.DeleteSubjectAsync(subject.Id), "Захист пов’язаного предмета");
Check((await journal.GetExamResultsAsync()).Single().Grade == 95, "Помилкові зміни не збережено");

await journal.DeleteExamResultAsync(exam.Id);
await journal.DeleteSubjectAsync(subject.Id);
await journal.DeleteStudentAsync(student.Id);
await journal.DeleteTeacherAsync(teacher.Id);
Check((await journal.GetExamResultsAsync()).Count == 0 && (await journal.GetStudentsAsync()).Count == 0
    && (await journal.GetSubjectsAsync()).Count == 0 && (await journal.GetTeachersAsync()).Count == 0,
    "Видалення тестових записів");
Console.WriteLine($"Успішно пройдено перевірок: {passed}. Тестова база SQLite у пам’яті.");

sealed class TestFactory(DbContextOptions<StudentPerformanceContext> options)
    : IDbContextFactory<StudentPerformanceContext>
{
    public StudentPerformanceContext CreateDbContext() => new(options);
    public Task<StudentPerformanceContext> CreateDbContextAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(CreateDbContext());
}
