namespace Contracts;

public sealed record BookRequest(string Id, string Isbn, string Title, int Year, bool IsIssued = false);
public sealed record BookPage(IReadOnlyList<BookRequest> Items, int Total);
