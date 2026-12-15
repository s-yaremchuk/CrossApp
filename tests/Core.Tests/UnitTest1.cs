using Core.Abstractions;
using Core.Domain;
using Core.Dto;
using Core.Import;
using Core.Services;
using Core.Storage;

namespace Core.Tests;

public sealed class CoreChecks
{
    private static BookCopy Copy(string id = "C") => BookCopy.Create(id, new("B", "isbn", "Назва", 2000));

    [Fact]
    public void RepeatedIssuePreservesState()
    {
        var service = new LendingService(new InMemoryBookStore());
        service.AddBook("C", Copy().ToDto().Book);
        service.IssueCopy("C");
        Assert.Throws<DomainException>(() => service.IssueCopy("C"));
        Assert.True(service.Find("C")!.IsIssued);
    }

    [Fact]
    public void AddedEventIsRaisedOnce()
    {
        var service = new LendingService(new InMemoryBookStore());
        int count = 0;
        service.Changed += (_, _) => count++;
        service.AddBook("C", Copy().ToDto().Book);
        Assert.Equal(1, count);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    public void TopHandlesLimits(int n, int expected) =>
        Assert.Equal(expected, ReportService.Top([Copy()], n).Count);

    [Fact]
    public void TopHasStableTieBreak() =>
        Assert.Equal(new[] { "A", "Z" }, ReportService.Top([Copy("Z"), Copy("A")], 2).Select(c => c.Id));

    [Fact]
    public void EmptyTotalsAreZero() => Assert.Equal(0, ReportService.Totals([]).Copies);

    [Fact]
    public async Task AlreadyCancelledStopsBeforeOpening()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            new LendingService(new InMemoryBookStore()).ImportAsync(new JsonCatalogImporter(), "absent", cts.Token));
    }

    [Fact]
    public async Task LinkedTimeoutCancelsImporter()
    {
        using var user = new CancellationTokenSource();
        using var timeout = new CancellationTokenSource(TimeSpan.FromMilliseconds(20));
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(user.Token, timeout.Token);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            new LendingService(new InMemoryBookStore()).ImportAsync(new WaitingImporter(), "", linked.Token));
        Assert.True(timeout.IsCancellationRequested);
        Assert.False(user.IsCancellationRequested);
    }

    [Fact]
    public async Task InvalidFileRecordProducesDomainError()
    {
        string file = Path.GetTempFileName();
        try
        {
            await File.WriteAllTextAsync(file, """[{"Id":"C","Book":{"Id":"B","Isbn":"","Title":"T","Year":2000}}]""");
            await Assert.ThrowsAsync<DomainException>(() => new JsonCatalogImporter().LoadAsync(file));
        }
        finally { File.Delete(file); }
    }

    [Fact]
    public void CoreHasNoOuterLayerDependencies()
    {
        var references = typeof(BookCopy).Assembly.GetReferencedAssemblies().Select(a => a.Name ?? "");
        Assert.DoesNotContain(references, name => name.Contains("EntityFrameworkCore") ||
            name.Contains("AspNetCore") || name is "Api" or "Infrastructure" or "Web");
    }

    private sealed class WaitingImporter : ICatalogImporter
    {
        public async Task<IReadOnlyList<BookCopy>> LoadAsync(string path, CancellationToken ct = default)
        {
            await Task.Delay(Timeout.Infinite, ct);
            return [];
        }
    }
}
