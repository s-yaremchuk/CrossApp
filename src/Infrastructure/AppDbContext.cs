using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public sealed class BookRow
{
    public string Isbn { get; set; } = "";
    public string Title { get; set; } = "";
    public int Year { get; set; }
    public List<CopyRow> Copies { get; set; } = [];
}
public sealed class CopyRow
{
    public string Id { get; set; } = "";
    public string Isbn { get; set; } = "";
    public bool IsIssued { get; set; }
    public BookRow Book { get; set; } = null!;
}
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<BookRow> Books => Set<BookRow>();
    public DbSet<CopyRow> Copies => Set<CopyRow>();
    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<BookRow>().HasKey(b => b.Isbn);
        model.Entity<BookRow>().Property(b => b.Title).IsRequired();
        model.Entity<CopyRow>().HasKey(c => c.Id);
        model.Entity<CopyRow>().HasOne(c => c.Book).WithMany(b => b.Copies)
            .HasForeignKey(c => c.Isbn).OnDelete(DeleteBehavior.Restrict);
    }
}
