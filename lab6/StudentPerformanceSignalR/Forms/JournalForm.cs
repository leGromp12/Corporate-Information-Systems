using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text.Json;

namespace StudentPerformanceSignalR.Forms;

public abstract class JournalForm
{
    [Range(0, int.MaxValue, ErrorMessage = "Некоректний ідентифікатор запису.")]
    public int Id { get; set; }
    public string? Version { get; set; }

    // Відбиток полів з БД. Він дозволяє виявити зміну, поки користувач редагував форму.
    protected static T WithVersion<T>(T form) where T : JournalForm
    {
        form.Version = Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(form)));
        return form;
    }

    public void CheckVersion(string? original)
    {
        if (original != Version)
            throw new ValidationException("Інший користувач уже змінив запис. Відкрийте його повторно.");
    }
}
