using System.Net.Http.Json;
using System.Net;
using System.Text.Json;

namespace StudentPerformanceRazor.Services;

// Усі звернення Razor Pages до даних проходять через HTTP та JSON.
public class JournalApi(HttpClient client)
{
    public async Task<List<T>> ListAsync<T>(string resource) =>
        await client.GetFromJsonAsync<List<T>>(resource) ?? new List<T>();

    public async Task<T?> GetAsync<T>(string resource, int id) where T : class
    {
        using var response = await client.GetAsync($"{resource}/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>();
    }

    public async Task<string?> CreateAsync<T>(string resource, T input)
    {
        using var response = await client.PostAsJsonAsync(resource, input);
        return await ErrorAsync(response);
    }

    public async Task<string?> UpdateAsync<T>(string resource, int id, T input)
    {
        using var response = await client.PutAsJsonAsync($"{resource}/{id}", input);
        return await ErrorAsync(response);
    }

    public async Task<string?> DeleteAsync(string resource, int id)
    {
        using var response = await client.DeleteAsync($"{resource}/{id}");
        return await ErrorAsync(response);
    }

    // Відображаємо помилки від API на відповідній формі.
    private static async Task<string?> ErrorAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return null;
        if (response.StatusCode == HttpStatusCode.NotFound) return "Запис уже видалено або не знайдено.";
        var fallback = $"Запит до API завершився помилкою {(int)response.StatusCode}.";
        try
        {
            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var root = doc.RootElement;
            if (root.TryGetProperty("message", out var message)) return message.GetString() ?? fallback;
            if (root.TryGetProperty("errors", out var errors))
                return string.Join(" ", errors.EnumerateObject().SelectMany(p =>
                    p.Value.EnumerateArray().Select(e => e.GetString())));
        }
        catch (JsonException) { return fallback; }
        return fallback;
    }
}
