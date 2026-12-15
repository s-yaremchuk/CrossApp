using Core.Abstractions;
using Core.Domain;
using Core.Storage;

namespace Api;

public sealed class MemoryApiStore : IBookStore
{
    private readonly object _gate = new();
    private readonly InMemoryBookStore _inner = new();
    public IReadOnlyList<BookCopy> List() { lock (_gate) return _inner.List(); }
    public BookCopy? GetById(string id) { lock (_gate) return _inner.GetById(id); }
    public void Add(BookCopy copy) { lock (_gate) _inner.Add(copy); }
    public void Update(BookCopy copy) { lock (_gate) _inner.Update(copy); }
    public bool Remove(string id) { lock (_gate) return _inner.Remove(id); }
}
