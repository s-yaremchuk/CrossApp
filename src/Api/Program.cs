using Api;
using Contracts;
using Core.Abstractions;
using Core.Domain;
using Core.Dto;
using Core.Services;
using Infrastructure;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase);
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainErrorHandler>();
var connection = new SqliteConnectionStringBuilder(
    builder.Configuration.GetConnectionString("AppDb") ?? "Data Source=data/app.db");
connection.DataSource = Path.GetFullPath(Path.IsPathRooted(connection.DataSource)
    ? connection.DataSource : Path.Combine(builder.Environment.ContentRootPath, connection.DataSource));
Directory.CreateDirectory(Path.GetDirectoryName(connection.DataSource)!);
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connection.ToString()));
builder.Services.AddScoped<IBookStore, EfBookStore>();
builder.Services.AddScoped<LendingService>();
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins(builder.Configuration["WebOrigin"] ?? "http://localhost:5180")
        .AllowAnyHeader().AllowAnyMethod()));
var app = builder.Build();
using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseCors();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
foreach (var prefix in new[] { "/api/books", "/api/v1/books" })
{
    var books = app.MapGroup(prefix);
    books.MapGet("/", (IBookStore store, int page = 1, int pageSize = 20, string? search = null, string? sort = null) =>
    {
        if (page < 1 || pageSize < 1 || pageSize > 100)
            return Results.ValidationProblem(new Dictionary<string, string[]> { ["page"] = ["Неправильна пагінація."] });
        var query = store.List().AsEnumerable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(c => c.ToDto().Book.Title.Contains(search, StringComparison.OrdinalIgnoreCase));
        var ordered = sort == "title" ? query.OrderBy(c => c.ToDto().Book.Title).ThenBy(c => c.Id) : query.OrderBy(c => c.Id);
        var rows = ordered.ToArray();
        return Results.Ok(new { items = rows.Skip((page - 1) * pageSize).Take(pageSize).Select(Response), total = rows.Length });
    });
    books.MapGet("/{id}", (string id, IBookStore store) =>
        store.GetById(id) is { } copy ? Results.Ok(Response(copy)) : Results.Problem(statusCode: 404, title: "Примірник не знайдено."));
    books.MapPost("/", (BookRequest request, IBookStore store) =>
    {
        var copy = Create(request);
        store.Add(copy);
        return Results.Created($"/api/books/{Uri.EscapeDataString(copy.Id)}", Response(copy));
    }).AddEndpointFilter<ValidationFilter>();
    books.MapPut("/{id}", (string id, BookRequest request, IBookStore store) =>
    {
        if (id != request.Id) return Results.ValidationProblem(new Dictionary<string, string[]> { ["Id"] = ["Номер у маршруті та тілі має збігатися."] });
        if (store.GetById(id) is null) return Results.Problem(statusCode: 404, title: "Примірник не знайдено.");
        store.Update(Create(request));
        return Results.NoContent();
    }).AddEndpointFilter<ValidationFilter>();
    books.MapDelete("/{id}", (string id, IBookStore store) =>
        store.Remove(id) ? Results.NoContent() : Results.Problem(statusCode: 404, title: "Примірник не знайдено."));
}
app.Run();

static BookCopy Create(BookRequest input) =>
    BookCopy.FromDto(new(input.Id, new(input.Isbn, input.Isbn, input.Title, input.Year), input.IsIssued));
static BookRequest Response(BookCopy copy) =>
    new(copy.Id, copy.Isbn, copy.ToDto().Book.Title, copy.ToDto().Book.Year, copy.IsIssued);

public partial class Program { }
