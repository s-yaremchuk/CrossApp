using Core.Domain;

namespace Core.Services;

public sealed record CopyLine(string Id, string Title, int Year, bool IsIssued);
public sealed record BookSummary(string Isbn, int Copies, int Issued);
public sealed record CatalogTotals(int Copies, int Issued, double AverageYear, int LatestYear);
public sealed record LendingSummary(string Isbn, int Loans);

public static class ReportService
{
    public static IReadOnlyList<CopyLine> Available(IEnumerable<BookCopy> source) =>
        source.Where(c => !c.IsIssued).OrderBy(c => c.Id, StringComparer.Ordinal)
            .Select(c => new CopyLine(c.Id, c.ToDto().Book.Title, c.ToDto().Book.Year, c.IsIssued)).ToArray();

    public static IReadOnlyList<CopyLine> Top(IEnumerable<BookCopy> source, int n) =>
        source.TopBy(c => c.ToDto().Book.Year, c => c.Id, n)
            .Select(c => new CopyLine(c.Id, c.ToDto().Book.Title, c.ToDto().Book.Year, c.IsIssued)).ToArray();

    public static IReadOnlyList<BookSummary> Groups(IEnumerable<BookCopy> source) =>
        source.GroupBy(c => c.Isbn, StringComparer.Ordinal)
            .Select(g => new BookSummary(g.Key, g.Count(), g.Count(c => c.IsIssued)))
            .OrderBy(g => g.Isbn, StringComparer.Ordinal).ToArray();

    public static IReadOnlyList<BookSummary> Popular(IEnumerable<BookCopy> source, int n) =>
        Groups(source).TopBy(g => g.Issued, g => g.Isbn, n).ToArray();

    public static CatalogTotals Totals(IEnumerable<BookCopy> source)
    {
        var rows = source.ToArray();
        return rows.Length == 0 ? new(0, 0, 0, 0) :
            new(rows.Length, rows.Count(c => c.IsIssued), rows.Average(c => c.ToDto().Book.Year),
                rows.Max(c => c.ToDto().Book.Year));
    }

    public static IReadOnlyList<BookSummary> QueryGroups(IEnumerable<BookCopy> source) =>
        (from c in source
         group c by c.Isbn into g
         orderby g.Key
         select new BookSummary(g.Key, g.Count(), g.Count(c => c.IsIssued))).ToArray();

    public static IReadOnlyList<LendingSummary> Lending(IEnumerable<BookCopy> copies, IEnumerable<Loan> loans) =>
        copies.GroupJoin(loans, c => c.Id, l => l.Copy.Id, (c, matches) => new { c.Isbn, Count = matches.Count() })
            .GroupBy(row => row.Isbn).Select(g => new LendingSummary(g.Key, g.Sum(row => row.Count)))
            .OrderBy(row => row.Isbn, StringComparer.Ordinal).ToArray();
}

public static class ReportExtensions
{
    public static IEnumerable<T> TopBy<T>(this IEnumerable<T> source, Func<T, int> score,
        Func<T, string> key, int n) =>
        source.OrderByDescending(score).ThenBy(key, StringComparer.Ordinal).Take(Math.Max(0, n));
}
