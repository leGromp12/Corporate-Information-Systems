using System.ComponentModel.DataAnnotations;
using JournalUI;
using JournalUI.Data;
using JournalUI.Forms;
using JournalUI.Services;
using Microsoft.EntityFrameworkCore;

namespace CheckJournal;

internal static class Checks
{
    public static async Task RunAsync(IServiceProvider services)
    {
        int n = 0;
        void Check(bool ok, string what)
        {
            if (!ok) throw new InvalidOperationException("Помилка перевірки. " + what);
            Console.WriteLine($"[OK] {++n}. {what}");
        }

        async Task Reject(Func<Task> operation, string fragment, string what)
        {
            try { await operation(); }
            catch (ValidationException ex) when (ex.Message.Contains(fragment, StringComparison.OrdinalIgnoreCase))
            {
                Check(true, what);
                return;
            }
            throw new InvalidOperationException("Операцію слід було відхилити. " + what);
        }

        var db = services.GetRequiredService<StudentPerformanceContext>();
        Check(db.Database.IsSqlite() && db.Database.GetConnectionString()!.Contains("Mode=Memory"),
            "Ізольована база SQLite у пам’яті");
        // ToQueryString лише формує SQL. Команда не виконується на сервері.
        var options = new DbContextOptionsBuilder<StudentPerformanceContext>()
            .UseSqlServer(JournalSetup.DefaultConnection).Options;
        await using (var sql = new StudentPerformanceContext(options))
        {
            var query = sql.ExamResults.Include(e => e.Student)
                .Include(e => e.Subject).ThenInclude(s => s.Teacher).ToQueryString();
            Check(new[]{"[dbo].[Students]","[dbo].[Teachers]","[dbo].[Subjects]","[dbo].[ExamResults]",
                "[ScholarshipAmount]"}.All(query.Contains), "SQL Server формує запит з усіма потрібними таблицями й стипендією");
        }
        var service = services.GetRequiredService<JournalService>();
        Check((await service.GetStudentsAsync()).Count == 10 && (await service.GetExamResultsAsync()).Count == 15,
            "Стартові навчальні дані");
        var t = new TeacherForm { LastName = "Демчук", FirstName = "Марія" };
        t.Id = await service.SaveTeacherAsync(t);
        Check(t.Id > 0, "Додавання викладача");
        var s = new StudentForm { LastName = "Тестова", FirstName = "Анна", Address = "м. Чернівці, вул. Навчальна, 11",
            Phone = "+380000000011", BirthDate = new DateOnly(2005,3,12), ScholarshipAmount = 2000 };
        s.Id = await service.SaveStudentAsync(s);
        Check(s.Id > 0, "Додавання студентки");
        var p = new SubjectForm { SubjectName = "Вебтехнології", TeacherID = t.Id };
        p.Id = await service.SaveSubjectAsync(p);
        Check(p.Id > 0, "Створення предмета");
        var exam = new ExamResultForm { StudentID = s.Id, SubjectID = p.Id, ExamDate = new DateOnly(2026,12,15), Grade = 85 };
        exam.Id = await service.SaveExamResultAsync(exam);
        Check(exam.Id > 0, "Створення результату іспиту");
        async Task<JournalUI.Models.ExamResult> FindExam() =>
            (await service.GetExamResultsAsync()).Single(x => x.ExamResultID == exam.Id);
        var row = await FindExam();
        Check(row.Student.FullName == "Тестова Анна" && row.Subject.Teacher.FullName == "Демчук Марія"
            && row.Subject.SubjectName == "Вебтехнології" && row.Grade == 85, "Читання зведеного рядка");
        var change = StudentForm.From(row.Student);
        change.ScholarshipAmount = 2900.50m;
        Check(row.Student.ScholarshipAmount == 2000, "Незбережена форма не змінює запис");
        await service.SaveStudentAsync(change);
        Check((await FindExam()).Student.ScholarshipAmount == 2900.50m, "Зміна стипендії");
        var teacher = TeacherForm.From(row.Subject.Teacher);
        teacher.MiddleName = "Іванівна";
        await service.SaveTeacherAsync(teacher);
        Check((await FindExam()).Subject.Teacher.MiddleName == "Іванівна", "Зміна ПІБ викладача");
        var subject = SubjectForm.From(row.Subject);
        subject.SubjectName = "Бізнес-аналітика";
        await service.SaveSubjectAsync(subject);
        Check((await FindExam()).Subject.SubjectName == "Бізнес-аналітика", "Зміна назви предмета");
        var edit = ExamResultForm.From(row);
        edit.Grade = 101;
        await Reject(() => service.SaveExamResultAsync(edit), "100", "Оцінку 101 відхилено");
        edit.Grade = 95;
        await service.SaveExamResultAsync(edit);
        Check((await FindExam()).Grade == 95, "Заміна оцінки 85 на 95");
        await Reject(() => service.SaveExamResultAsync(edit), "змінив", "Відхилення застарілої версії");
        await Reject(() => service.DeleteExamResultAsync(exam.Id, edit.Version!), "змінив", "Захист від видалення старої версії");
        s.ScholarshipAmount = -1;
        await Reject(() => service.SaveStudentAsync(s), "Сума", "Заборона від’ємної стипендії");
        s.ScholarshipAmount = 2.009m;
        await Reject(() => service.SaveStudentAsync(s), "десяткових", "Перевірка точності стипендії");
        s.ScholarshipAmount = 0;
        s.BirthDate = DateOnly.FromDateTime(DateTime.Today.AddDays(1));
        await Reject(() => service.SaveStudentAsync(s), "майбутньому", "Перевірка дати народження");
        exam.SubjectID = int.MaxValue;
        await Reject(() => service.SaveExamResultAsync(exam), "відсутній", "Перевірка існування предмета");
        var now = await FindExam();
        string sv = StudentForm.From(now.Student).Version!, tv = TeacherForm.From(now.Subject.Teacher).Version!,
            pv = SubjectForm.From(now.Subject).Version!, ev = ExamResultForm.From(now).Version!;
        await Reject(() => service.DeleteStudentAsync(s.Id, sv), "результати", "Захист студента з іспитами");
        await Reject(() => service.DeleteSubjectAsync(p.Id, pv), "результати", "Захист предмета з іспитами");
        await Reject(() => service.DeleteTeacherAsync(t.Id, tv), "закріплено", "Захист викладача з предметами");
        await service.DeleteExamResultAsync(exam.Id, ev);
        Check((await service.GetExamResultsAsync()).Count == 15, "Видалення іспиту");
        await service.DeleteSubjectAsync(p.Id, pv);
        Check((await service.GetSubjectsAsync()).Count == 4, "Видалення предмета");
        await service.DeleteTeacherAsync(t.Id, tv);
        Check((await service.GetTeachersAsync()).Count == 2, "Видалення викладача");
        await service.DeleteStudentAsync(s.Id, sv);
        Check((await service.GetStudentsAsync()).Count == 10, "Видалення студента");
        Console.WriteLine($"Успішно пройдено перевірок: {n}. З’єднання з SQL Server не відкривалося.");
    }
}
