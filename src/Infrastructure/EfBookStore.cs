using Core.Abstractions;
using Core.Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public sealed class EfBookStore(AppDbContext db) : IBookStore
{
    public IReadOnlyList<BookCopy> List() =>
        db.Copies.AsNoTracking().Include(c => c.Book).OrderBy(c => c.Id).AsEnumerable().Select(Map).ToArray();
    public BookCopy? GetById(string id) =>
        db.Copies.AsNoTracking().Include(c => c.Book).FirstOrDefault(c => c.Id == id) is { } row ? Map(row) : null;

    public void Add(BookCopy copy)
    {
        if (db.Copies.Any(c => c.Id == copy.Id)) throw new DomainException($"Примірник {copy.Id} вже існує.");
        var book = EnsureBook(copy);
        db.Copies.Add(new CopyRow { Id = copy.Id, Isbn = copy.Isbn, IsIssued = copy.IsIssued, Book = book });
        Save();
    }

    public void Update(BookCopy copy)
    {
        var row = db.Copies.Find(copy.Id) ?? throw new KeyNotFoundException($"Примірник {copy.Id} не знайдено.");
        row.Book = EnsureBook(copy);
        row.Isbn = copy.Isbn;
        row.IsIssued = copy.IsIssued;
        Save();
    }

    public bool Remove(string id)
    {
        var row = db.Copies.Find(id);
        if (row is null) return false;
        db.Copies.Remove(row);
        Save();
        return true;
    }

    private BookRow EnsureBook(BookCopy copy)
    {
        var dto = copy.ToDto().Book;
        var row = db.Books.Find(dto.Isbn);
        if (row is null)
        {
            row = new BookRow { Isbn = dto.Isbn };
            db.Books.Add(row);
        }
        row.Title = dto.Title;
        row.Year = dto.Year;
        return row;
    }

    private void Save()
    {
        try { db.SaveChanges(); }
        catch (DbUpdateException ex)
        {
            db.ChangeTracker.Clear();
            throw new DomainException("Не вдалося зберегти запис: конфлікт даних.", ex);
        }
    }

    private static BookCopy Map(CopyRow row) =>
        BookCopy.FromDto(new(row.Id, new(row.Isbn, row.Isbn, row.Book.Title, row.Book.Year), row.IsIssued));
}
