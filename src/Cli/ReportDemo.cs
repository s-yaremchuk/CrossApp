using System.Diagnostics;
using Core.Domain;
using Core.Services;

internal static class ReportDemo
{
    public static int Run(string command, IEnumerable<BookCopy> items)
    {
        switch (command)
        {
            case "report-top": Print(ReportService.Top(items, 5)); break;
            case "report-low": Print(ReportService.Available(items)); break;
            case "report-groups":
                foreach (var g in ReportService.Groups(items))
                    Console.WriteLine($"{g.Isbn,-14} примірників {g.Copies,3} видано {g.Issued,3}");
                break;
            case "report-sum": Console.WriteLine(ReportService.Totals(items)); break;
            case "report-deferred":
                var source = items.ToList();
                var query = source.Where(c => !c.IsIssued);
                Console.WriteLine($"До: {query.Count()}");
                source.Add(BookCopy.Create("extra", source.First().ToDto().Book));
                Console.WriteLine($"Після: {query.Count()}");
                var snapshot = query.ToArray();
                source.Clear();
                Console.WriteLine($"Знімок: {snapshot.Length}");
                break;
            case "report-bonus":
                var copies = items.ToArray();
                var register = new LoanRegister();
                register.Issue("L-demo", copies[0], "R-demo", new DateOnly(2026, 10, 12));
                foreach (var g in ReportService.Lending(copies, register.Loans)) Console.WriteLine(g);
                foreach (var g in ReportService.Popular(copies, 2)) Console.WriteLine(g);
                Console.WriteLine($"Синтаксиси рівні: {ReportService.Groups(copies).SequenceEqual(ReportService.QueryGroups(copies))}");
                var large = Enumerable.Range(0, 100000).Select(i =>
                    BookCopy.Create(i.ToString("D6"), copies[i % copies.Length].ToDto().Book)).ToArray();
                var watch = Stopwatch.StartNew();
                var direct = ReportService.Top(large, 5);
                Console.WriteLine($"Без проміжного ToList: {watch.Elapsed.TotalMilliseconds:F3} ms");
                watch.Restart();
                var materialized = ReportService.Top(large.Where(c => true).ToList(), 5);
                Console.WriteLine($"З проміжним ToList: {watch.Elapsed.TotalMilliseconds:F3} ms; рівні: {direct.SequenceEqual(materialized)}");
                break;
            default: Console.Error.WriteLine("Невідомий звіт."); return 1;
        }
        return 0;
    }

    private static void Print(IEnumerable<CopyLine> lines)
    {
        foreach (var l in lines) Console.WriteLine($"{l.Id,-12} {l.Title,-30} {l.Year,4} видано={l.IsIssued}");
    }
}
