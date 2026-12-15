using Core.Abstractions;
using Core.Domain;
using Core.Import;
using Core.Services;

internal static class AsyncImportDemo
{
    public static async Task<int> RunAsync(IBookStore store, string path, bool cancel)
    {
        using var user = new CancellationTokenSource();
        using var timeout = new CancellationTokenSource();
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(user.Token, timeout.Token);
        ConsoleCancelEventHandler handler = (_, e) => { e.Cancel = true; user.Cancel(); };
        Console.CancelKeyPress += handler;
        if (cancel) timeout.Cancel();
        else timeout.CancelAfter(TimeSpan.FromSeconds(30));
        try
        {
            var service = new LendingService(store);
            var progress = new Progress<int>(percent => Console.WriteLine($"Імпорт: {percent}%"));
            Console.WriteLine($"Додано: {await service.ImportAsync(new JsonCatalogImporter(), path, linked.Token, progress)}");
            return 0;
        }
        catch (OperationCanceledException) { Console.WriteLine("Імпорт скасовано."); return 2; }
        catch (DomainException ex) { Console.Error.WriteLine($"Дані відхилено: {ex.Message}"); return 1; }
        catch (Exception ex) when (ex is IOException or System.Text.Json.JsonException or UnauthorizedAccessException)
        { Console.Error.WriteLine($"Не вдалося прочитати файл: {ex.Message}"); return 1; }
        finally { Console.CancelKeyPress -= handler; }
    }
}
