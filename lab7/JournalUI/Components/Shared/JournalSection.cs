using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using JournalUI.Services;

namespace JournalUI.Components.Shared;

public enum PanelView { List, Details, Edit, Delete }

// Спільний стан сторінки. Вибір рядка, редагування та підтвердження
// видалення змінюють вміст компонента без переходу на іншу адресу.
public abstract class JournalSection<TRow, TForm> : ComponentBase
    where TRow : class
    where TForm : class, new()
{
    [Inject] protected JournalService Journal { get; set; } = null!;
    [Inject] protected ILogger<JournalService> Log { get; set; } = null!;

    protected List<TRow> Rows { get; private set; } = new();
    protected TRow? Selected { get; private set; }
    protected TForm Input { get; private set; } = new();
    protected PanelView Mode { get; private set; } = PanelView.List;
    protected bool Busy { get; private set; }
    protected bool Ready { get; private set; }
    protected string? Error { get; set; }
    protected string? Success { get; set; }

    protected string Search { get; set; } = "";
    protected List<TRow> Filtered => string.IsNullOrWhiteSpace(Search) ? Rows :
        Rows.Where(x => SearchText(x).Contains(Search.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
    protected abstract string SearchText(TRow row);
    protected abstract Task<List<TRow>> LoadRowsAsync();
    protected abstract TForm CopyRow(TRow row);
    protected abstract Task<int> StoreAsync(TForm input);
    protected abstract Task RemoveAsync(TRow row);
    protected virtual Task LoadOptionsAsync() => Task.CompletedTask;

    protected override Task OnInitializedAsync() => RefreshAsync();

    protected async Task RefreshAsync()
    {
        if (Busy) return;
        Busy = true;
        Success = null;
        try { await ReloadAsync(); }
        finally { Busy = false; }
    }

    private async Task ReloadAsync()
    {
        Error = null;
        Ready = false;
        try
        {
            Rows = await LoadRowsAsync();
            await LoadOptionsAsync();
            Ready = true;
        }
        catch (Exception ex)
        {
            Log.LogError(ex, "Не вдалося прочитати дані журналу");
            Error = "Не вдалося завантажити дані. Перевірте SQLEXPRESS, базу StudentPerformance і рядок підключення.";
        }
    }

    protected void Show(PanelView view, TRow? row = null)
    {
        if (Busy) return;
        Error = Success = null;
        Selected = row;
        if (view == PanelView.Edit)
            Input = row == null ? new TForm() : CopyRow(row);
        Mode = view;
    }

    protected void Cancel() => Show(PanelView.List);
    protected void AddRow() => Show(PanelView.Edit);

    protected Task SaveAsync() => CommitAsync(PanelView.Edit);
    protected Task DeleteAsync() => CommitAsync(PanelView.Delete);

    private async Task CommitAsync(PanelView expected)
    {
        if (Busy || Mode != expected) return;
        Busy = true;
        Error = Success = null;
        try
        {
            if (expected == PanelView.Delete)
            {
                if (Selected == null) return;
                await RemoveAsync(Selected);
                Success = "Запис видалено.";
            }
            else
            {
                await StoreAsync(Input);
                Success = Selected == null ? "Запис додано." : "Зміни збережено.";
            }

            // Навіть у разі збою повторного читання не надсилаємо запис удруге.
            Mode = PanelView.List;
            Selected = null;
            Search = "";
            await ReloadAsync();
        }
        catch (ValidationException ex) { Error = ex.Message; }
        catch (DbUpdateConcurrencyException)
        {
            Error = "Запис уже змінено або видалено. Поверніться до списку й оновіть дані.";
        }
        catch (DbUpdateException ex)
        {
            Log.LogWarning(ex, "Помилка збереження у базі");
            Error = "Не вдалося записати зміни. Перевірте дані та зв’язки з іншими таблицями.";
        }
        catch (Exception ex)
        {
            Log.LogError(ex, "Помилка під час збереження");
            Error = "Помилка з’єднання. Перед повторною спробою оновіть список і перевірте, чи збережено зміни.";
        }
        finally { Busy = false; }
    }
}
