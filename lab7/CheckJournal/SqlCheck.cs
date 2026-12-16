using JournalUI;
using JournalUI.Services;
using Microsoft.Data.SqlClient;

namespace CheckJournal;

// Ті самі запити SELECT, які використовує інтерфейс. Виводимо лише кількість записів.
internal static class SqlCheck
{
    public static async Task<int> RunAsync()
    {
        try
        {
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddJournal(false, Environment.GetEnvironmentVariable("JOURNAL7_SQL"));
            await using var provider = services.BuildServiceProvider();
            await using var scope = provider.CreateAsyncScope();
            var journal = scope.ServiceProvider.GetRequiredService<JournalService>();
            Console.WriteLine($"Students     {(await journal.GetStudentsAsync()).Count}");
            Console.WriteLine($"Teachers     {(await journal.GetTeachersAsync()).Count}");
            Console.WriteLine($"Subjects     {(await journal.GetSubjectsAsync()).Count}");
            Console.WriteLine($"ExamResults  {(await journal.GetExamResultsAsync()).Count}");
            Console.WriteLine("Усі чотири запити виконано. Дані залишилися без змін.");
            return 0;
        }
        catch (SqlException ex)
        {
            Console.Error.WriteLine($"Помилка SQL Server {ex.Number}. " + (ex.Number switch
            {
                207 or 208 => "Перевірте таблиці й колонки за допомогою CheckDatabase.sql.",
                18456 or 4060 => "Перевірте назву бази та права облікового запису Windows.",
                _ => @"Перевірте службу SQL Server (SQLEXPRESS) і підключення в SSMS."
            }));
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Помилка читання ({ex.GetType().Name}). Перевірте рядок підключення, типи та обов’язкові поля в CheckDatabase.sql.");
        }
        return 1;
    }
}
