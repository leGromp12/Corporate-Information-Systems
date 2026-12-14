using System.Net.Http.Json;
using System.Text.Json;

// Окрема перевірка запущеного сайту. Без --crud виконуються лише GET.
using var http = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false, UseProxy = false })
{
    BaseAddress = new Uri("http://localhost:5184/"),
    Timeout = TimeSpan.FromSeconds(60)
};
var created = new Stack<string>();
string stamp = Guid.NewGuid().ToString("N")[..7];
bool failed = false;

async Task<string> Request(HttpMethod method, string path, int expected, object? payload = null)
{
    using var request = new HttpRequestMessage(method, path);
    if (payload != null) request.Content = JsonContent.Create(payload);
    using var response = await http.SendAsync(request);
    var content = await response.Content.ReadAsStringAsync();
    int code = (int)response.StatusCode;
    Console.WriteLine($"{method,-6} /{path,-36} {code}");
    if (code != expected)
        throw new InvalidOperationException($"Для /{path} очікувався HTTP {expected}, отримано {code}.");
    return content;
}

async Task<int> Add(string resource, object value)
{
    var path = "api/" + resource;
    string body = await Request(HttpMethod.Post, path, 201, value);
    using var result = JsonDocument.Parse(body);
    var id = result.RootElement.GetProperty("id").GetInt32();
    if (id <= 0) throw new InvalidOperationException("API не повернув коректний ID.");
    created.Push($"{path}/{id}");
    return id;
}

async Task CheckLists()
{
    int exams = 0;
    foreach (var section in new[] { "Students", "Teachers", "Subjects", "ExamResults", "Performance" })
    {
        string resource = section.ToLowerInvariant();
        bool summary = section == "Performance";
        var json = await Request(HttpMethod.Get, "api/" + resource, 200);
        using var doc = JsonDocument.Parse(json);
        int count = doc.RootElement.GetArrayLength();
        Console.WriteLine($"       Записів: {count}");
        if (section == "ExamResults") exams = count;
        if (summary && count != exams) throw new Exception("Кількість іспитів та рядків зведення різна.");
        var html = await Request(HttpMethod.Get, summary ? "" : section, 200);
        if (!html.Contains("<table>") || !html.Contains($"/api/{resource}"))
            throw new Exception($"Не знайдено таблицю або посилання API для {section}.");
        if (summary) continue;
        var create = await Request(HttpMethod.Get, section + "/Create", 200);
        if (!create.Contains("__RequestVerificationToken")) throw new Exception("Не знайдено токен форми.");
        if (count > 0)
        {
            var id = doc.RootElement[0].GetProperty("id").GetInt32();
            foreach (var page in new[] { "Details", "Edit", "Delete" })
                await Request(HttpMethod.Get, $"{section}/{page}/{id}", 200);
        }
    }
}

async Task CheckCrud()
{
    Console.WriteLine($"Тестова позначка: {stamp}");
    var teacherId = await Add("teachers", new { lastName = "Тест-" + stamp, firstName = "Іван" });
    var studentId = await Add("students", new {
        lastName = "Тест-" + stamp, firstName = "Анна", address = "Чернівці, тестова адреса",
        phone = "+380000000000", birthDate = "2005-03-12", scholarshipAmount = 2000m });
    var subjectId = await Add("subjects", new { subjectName = "Тест-" + stamp, teacherID = teacherId });
    object Exam(int grade) => new { studentID = studentId, subjectID = subjectId, examDate = "2026-06-25", grade };
    var examId = await Add("examresults", Exam(85));
    var path = $"api/examresults/{examId}";

    await Request(HttpMethod.Put, $"api/teachers/{teacherId}", 204,
        new { lastName = "Тест-" + stamp, firstName = "Максим" });
    await Request(HttpMethod.Put, $"api/students/{studentId}", 204, new {
        lastName = "Тест-" + stamp, firstName = "Анна", address = "Чернівці, тестова адреса",
        phone = "+380000000000", birthDate = "2005-03-12", scholarshipAmount = 2900m });
    await Request(HttpMethod.Put, $"api/subjects/{subjectId}", 204,
        new { subjectName = "Тест API-" + stamp, teacherID = teacherId });
    await Request(HttpMethod.Put, path, 400, Exam(101));
    await Request(HttpMethod.Put, path, 204, Exam(95));
    await Request(HttpMethod.Delete, $"api/students/{studentId}", 409);
    await Request(HttpMethod.Delete, $"api/subjects/{subjectId}", 409);
    await Request(HttpMethod.Delete, $"api/teachers/{teacherId}", 409);
    foreach (var key in created) await Request(HttpMethod.Get, key, 200);

    using var doc = JsonDocument.Parse(await Request(HttpMethod.Get, "api/performance", 200));
    var row = doc.RootElement.EnumerateArray().Single(x => x.GetProperty("examId").GetInt32() == examId);
    if (row.GetProperty("grade").GetInt32() != 95 ||
        row.GetProperty("scholarshipAmount").GetDecimal() != 2900m ||
        row.GetProperty("subjectName").GetString() != "Тест API-" + stamp ||
        row.GetProperty("teacherName").GetString() != "Тест-" + stamp + " Максим")
        throw new Exception("Зведення не відобразило всі зміни.");
    var journal = await Request(HttpMethod.Get, "", 200);
    if (!journal.Contains(stamp)) throw new Exception("Тестовий результат відсутній у журналі.");
}

try
{
    await CheckLists();
    if (args.Contains("--crud")) await CheckCrud();
}
catch (Exception e)
{
    Console.Error.WriteLine("Помилка перевірки: " + e.Message);
    failed = true;
}
finally
{
    // Звертаємося лише до ID, отриманих через POST поточного запуску.
    while (created.TryPop(out string? path))
    {
        try
        {
            await Request(HttpMethod.Delete, path, 204);
            await Request(HttpMethod.Get, path, 404);
        }
        catch (Exception e)
        {
            failed = true;
            Console.Error.WriteLine($"Перевірте тестовий запис {path} вручну. {e.Message}");
        }
    }
}
Console.WriteLine(failed ? "Перевірка не пройдена." : "Перевірку пройдено.");
return failed ? 1 : 0;
