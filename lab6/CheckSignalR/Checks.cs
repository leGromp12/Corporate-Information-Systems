using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.SignalR.Client;
using StudentPerformanceSignalR.Forms;
using StudentPerformanceSignalR.Hubs;
using StudentPerformanceSignalR.Services;
using System.Threading.Channels;

internal static class Checks
{
    public static async Task RunAsync(string url)
    {
        // Два незалежні підключення через реальний HTTP-сервер Kestrel.
        await using var a = new HubConnectionBuilder().WithUrl(url).Build();
        await using var b = new HubConnectionBuilder().WithUrl(url).Build();
        var events = Channel.CreateUnbounded<JournalChange>();
        using var sub = b.On<JournalChange>("JournalChanged", change => { events.Writer.TryWrite(change); });
        await Task.WhenAll(a.StartAsync(), b.StartAsync());
        int count = 0;

        void Check(bool ok, string description)
        {
            if (!ok) throw new InvalidOperationException("Помилка перевірки. " + description);
            Console.WriteLine($"[OK] {++count}. {description}");
        }

        async Task<JournalChange> Expect(Task<JournalChange> call, string table, string action)
        {
            var response = await call;
            var notification = await events.Reader.ReadAsync().AsTask().WaitAsync(TimeSpan.FromSeconds(8));
            Check(response == notification && response.Entity == table && response.Action == action &&
                  response.Id > 0, $"{table} / {action} — другий клієнт отримав JournalChanged");
            return response;
        }

        async Task Reject(Task<JournalChange> call, string expected, string label)
        {
            try { await call; }
            catch (HubException ex) when (ex.Message.Contains(expected, StringComparison.OrdinalIgnoreCase))
            {
                Check(true, label);
                return;
            }
            throw new InvalidOperationException("Сервер мав відхилити дію. " + label);
        }

        Task<JournalData> Read() => b.InvokeAsync<JournalData>("GetJournal");
        Task<JournalChange> Save(string type, JournalForm form) =>
            a.InvokeAsync<JournalChange>("Save" + type, form);
        Task<JournalChange> Delete(string type, JournalForm form) =>
            a.InvokeAsync<JournalChange>("Delete" + type, form.Id, form.Version!);

        Check((await Read()).Demo && a.ConnectionId != b.ConnectionId, "Два клієнти, ізольована база SQLite");
        var teacher = await Expect(Save("Teacher", new TeacherForm {
            FirstName = "Іван", LastName = "Тестовий" }), "teachers", "created");
        var student = await Expect(Save("Student", new StudentForm {
            LastName = "Тестова", FirstName = "Анна", BirthDate = new DateOnly(2005, 3, 12),
            Phone = "+380000000000", Address = "м. Чернівці, вул. Навчальна, 1", ScholarshipAmount = 2000
        }), "students", "created");
        var subject = await Expect(Save("Subject", new SubjectForm {
            SubjectName = "Бази даних", TeacherID = teacher.Id }), "subjects", "created");
        var exam = await Expect(Save("ExamResult", new ExamResultForm {
            StudentID = student.Id, SubjectID = subject.Id, Grade = 85, ExamDate = new DateOnly(2026, 6, 25)
        }), "examResults", "created");
        var first = await Read();
        var old = first.ExamResults.Single();
        Check(old.Grade == 85 && old.Id == exam.Id && old.StudentID == first.Students.Single().Id &&
            old.SubjectID == first.Subjects.Single().Id && first.Subjects.Single().TeacherID == first.Teachers.Single().Id,
            "Читання та зв’язки чотирьох таблиць");

        var edit = await Read();
        edit.Teachers[0].FirstName = "Петро";
        edit.Students[0].ScholarshipAmount = 2900.50m;
        edit.Subjects[0].SubjectName = "Програмування";
        edit.ExamResults[0].Grade = 95;
        await Expect(Save("Teacher", edit.Teachers[0]), "teachers", "updated");
        await Expect(Save("Student", edit.Students[0]), "students", "updated");
        await Expect(Save("Subject", edit.Subjects[0]), "subjects", "updated");
        await Expect(Save("ExamResult", edit.ExamResults[0]), "examResults", "updated");
        var current = await Read();
        Check(current.ExamResults.Single().Grade == 95 && current.Students.Single().ScholarshipAmount == 2900.50m
            && current.Teachers.Single().FirstName == "Петро" && current.Subjects.Single().SubjectName == "Програмування",
            "Другий клієнт прочитав оновлені значення");
        old.Grade = 70;
        await Reject(Save("ExamResult", old), "змінив", "Захист від перезапису застарілою формою");
        await Reject(Delete("ExamResult", old), "змінив", "Захист від видалення застарілої версії");
        var bad = (await Read()).ExamResults[0];
        bad.Grade = 101;
        await Reject(Save("ExamResult", bad), "100", "Оцінку 101 відхилено");
        bad.Grade = 85;
        bad.SubjectID = int.MaxValue;
        await Reject(Save("ExamResult", bad), "відсутній", "Перевірка існування предмета");
        var person = (await Read()).Students[0];
        person.ScholarshipAmount = -1m;
        await Reject(Save("Student", person), "Сума", "Від’ємну стипендію відхилено");
        person.ScholarshipAmount = 500.123m;
        await Reject(Save("Student", person), "десяткових", "Перевірка точності стипендії");
        person.ScholarshipAmount = 0;
        person.BirthDate = DateOnly.FromDateTime(DateTime.Today.AddDays(1));
        await Reject(Save("Student", person), "майбутньому", "Перевірка дати народження");
        await Reject(Delete("Teacher", current.Teachers[0]), "закріплено", "Захист викладача з предметами");
        await Reject(Delete("Student", current.Students[0]), "результати", "Захист студента з іспитами");
        await Reject(Delete("Subject", current.Subjects[0]), "результати", "Захист предмета з іспитами");
        Check((await Read()).ExamResults.Single().Grade == 95 && !events.Reader.TryPeek(out _),
            "Відхилені дії не змінюють дані та не розсилають сповіщення");
        await Expect(Delete("ExamResult", current.ExamResults[0]), "examResults", "deleted");
        await Expect(Delete("Subject", current.Subjects[0]), "subjects", "deleted");
        await Expect(Delete("Student", current.Students[0]), "students", "deleted");
        await Expect(Delete("Teacher", current.Teachers[0]), "teachers", "deleted");
        var last = await Read();
        Check(last.Students.Length + last.Teachers.Length + last.Subjects.Length + last.ExamResults.Length == 0,
            "Усі тестові записи видалено");
        Console.WriteLine($"Успішно пройдено перевірок: {count}. SQL Server не використовувався.");
    }
}
