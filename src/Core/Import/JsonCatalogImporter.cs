using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using Core.Abstractions;
using Core.Domain;
using Core.Dto;

namespace Core.Import;

public sealed class JsonCatalogImporter : ICatalogImporter
{
    public async Task<IReadOnlyList<BookCopy>> LoadAsync(string path, CancellationToken ct = default)
    {
        var items = new List<BookCopy>();
        await foreach (var copy in StreamAsync(path, ct)) items.Add(copy);
        return items.AsReadOnly();
    }

    public async IAsyncEnumerable<BookCopy> StreamAsync(string path,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        await using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, true);
        int index = 0;
        await foreach (var dto in JsonSerializer.DeserializeAsyncEnumerable(stream,
            ImportJson.Default.BookCopyDto, cancellationToken: ct))
        {
            ct.ThrowIfCancellationRequested();
            index++;
            BookCopy copy;
            try { copy = BookCopy.FromDto(dto ?? throw new ArgumentException("Порожній запис.")); }
            catch (ArgumentException ex) { throw new DomainException($"Запис {index}: {ex.Message}", ex); }
            yield return copy;
        }
    }
}

[JsonSerializable(typeof(BookCopyDto))]
internal partial class ImportJson : JsonSerializerContext { }
