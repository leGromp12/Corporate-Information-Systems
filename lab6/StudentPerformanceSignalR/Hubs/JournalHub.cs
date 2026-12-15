using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using StudentPerformanceSignalR.Forms;
using StudentPerformanceSignalR.Services;
using System.ComponentModel.DataAnnotations;

namespace StudentPerformanceSignalR.Hubs;

public sealed record JournalChange(string Entity, string Action, int Id);

public sealed class JournalHub(JournalService journal, ILogger<JournalHub> log) : Hub
{
    public Task<JournalData> GetJournal() => Execute(journal.GetJournalAsync);

    // Id = 0 створює новий запис, додатний Id редагує наявний.
    public Task<JournalChange> SaveStudent(StudentForm form) =>
        Save("students", form, journal.SaveStudentAsync);
    public Task<JournalChange> SaveTeacher(TeacherForm form) =>
        Save("teachers", form, journal.SaveTeacherAsync);
    public Task<JournalChange> SaveSubject(SubjectForm form) =>
        Save("subjects", form, journal.SaveSubjectAsync);
    public Task<JournalChange> SaveExamResult(ExamResultForm form) =>
        Save("examResults", form, journal.SaveExamResultAsync);

    public Task<JournalChange> DeleteStudent(int id, string version) =>
        Delete("students", id, version, journal.DeleteStudentAsync);
    public Task<JournalChange> DeleteTeacher(int id, string version) =>
        Delete("teachers", id, version, journal.DeleteTeacherAsync);
    public Task<JournalChange> DeleteSubject(int id, string version) =>
        Delete("subjects", id, version, journal.DeleteSubjectAsync);
    public Task<JournalChange> DeleteExamResult(int id, string version) =>
        Delete("examResults", id, version, journal.DeleteExamResultAsync);

    private async Task<JournalChange> Save<T>(string entity, T form, Func<T, Task<int>> save)
        where T : JournalForm
    {
        if (form is null) throw new HubException("Не передано дані форми.");
        var id = await Execute(() => save(form));
        return await Publish(new(entity, form.Id == 0 ? "created" : "updated", id));
    }

    private async Task<JournalChange> Delete(string entity, int id, string version,
        Func<int, string, Task> delete)
    {
        await Execute(async () => { await delete(id, version); return id; });
        return await Publish(new(entity, "deleted", id));
    }

    private async Task<JournalChange> Publish(JournalChange change)
    {
        // Дані вже збережені. Автор зміни отримує результат виклику, інші вкладки
        // отримують тільки назву дії, таблицю та ключ, потім оновлюють свої дані.
        try { await Clients.Others.SendAsync("JournalChanged", change); }
        catch (Exception ex) { log.LogWarning(ex, "Не вдалося надіслати JournalChanged"); }
        return change;
    }

    private async Task<T> Execute<T>(Func<Task<T>> work)
    {
        try { return await work(); }
        catch (ValidationException ex) { throw new HubException(ex.Message); }
        catch (DbUpdateConcurrencyException)
        {
            throw new HubException("Запис уже змінено або видалено. Оновіть журнал.");
        }
        catch (DbUpdateException ex)
        {
            log.LogWarning(ex, "Не вдалося зберегти запис");
            throw new HubException("Перевірте дані та зв’язки з іншими таблицями.");
        }
        catch (Exception ex)
        {
            log.LogError(ex, "Помилка доступу до журналу");
            throw new HubException("Немає доступу до бази. Перевірте SQL Server і підключення до StudentPerformance.");
        }
    }
}
