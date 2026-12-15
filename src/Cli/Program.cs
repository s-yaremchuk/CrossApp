using System.Text;
using System.Text.Json;
using Core;
using Core.Abstractions;
using Core.Dto;
using Core.Import;
using Core.Services;
using Core.Storage;

Console.OutputEncoding = Encoding.UTF8;

if (args is ["config"])
{
    var config = CliConfiguration.Build();
    Console.WriteLine($"Файл: {CliConfiguration.DataPath}");
    Console.WriteLine($"Профіль: {config["EnvironmentName"]}");
    Console.WriteLine($"Секрет налаштовано: {!string.IsNullOrEmpty(config["Integration:ApiKey"])}");
    return 0;
}
if (args is ["export"])
{
    var exportStore = new FileBookStore(CliConfiguration.DataPath);
    foreach (var copy in SampleData.Copies())
        if (exportStore.GetById(copy.Id) is null) exportStore.Add(copy);
    Console.WriteLine($"Експортовано: {exportStore.List().Count}; {CliConfiguration.DataPath}");
    return 0;
}


if (args.Length is 2 or 3 && args[0] == "import-async")
    return await AsyncImportDemo.RunAsync(StoreFactory.Create([]), args[1], args.Contains("--cancel"));

if (args.FirstOrDefault()?.StartsWith("report-", StringComparison.Ordinal) == true)
    return ReportDemo.Run(args[0], StoreFactory.Create(args.Skip(1).ToArray()).List());

if (args is ["--storage", var action, var storePath])
    return StorageDemo.Run(action, storePath);

if (args is ["--events"] or ["--events", "--sink-console"] or ["--events", "--sink-file"])
{
    INotificationSink? sink = args.Last() switch
    {
        "--sink-console" => new ConsoleSink(),
        "--sink-file" => new FileSink(Path.Combine(AppContext.BaseDirectory, "logs", "sink.log")),
        _ => null
    };
    return EventDemo.Run(StoreFactory.Create([]), sink);
}

if (args.All(a => a is "--file" or "--cache"))
{
    try
    {
        var store = StoreFactory.Create(args);
        Console.WriteLine($"Сховище: {store.GetType().Name}");
        if (args.Contains("--file")) Console.WriteLine($"Файл: {StoreFactory.DataPath}");
        CatalogDemo.Run(new LendingService(store));
        if (store is CachingBookStore cache) Console.WriteLine($"Влучання кешу: {cache.Hits}");
        return 0;
    }
    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException
        or InvalidOperationException or ArgumentException or InvalidDataException)
    {
        Console.Error.WriteLine(ex.Message);
        return 1;
    }
}

if (args is ["--loans"])
    return LoanDemo.Run();

if (args is ["--environment"] or ["--json"])
{
    EnvironmentReport report = EnvironmentInfo.Collect();

    if (args.Contains("--json"))
    {
        Console.WriteLine(JsonSerializer.Serialize(report, ReportJsonContext.Default.EnvironmentReport));
        return 0;
    }

    Console.WriteLine("CrossApp — інформація про середовище");
    Console.WriteLine("Студент: Яремчук Сергій, ФЕІ-33с");
    Console.WriteLine(new string('-', 60));
    Console.WriteLine($"ОС                 : {report.OsDescription}");
    Console.WriteLine($"ОС (Environment)   : {report.OsVersion}");
    Console.WriteLine($"Версія CLR         : {report.ClrVersion}");
    Console.WriteLine($"Runtime            : {report.FrameworkDescription}");
    Console.WriteLine($"Архітектура        : {report.ProcessArchitecture}");
    Console.WriteLine($"RID (визначено)    : {report.DetectedRid}");
    Console.WriteLine($"RID (від .NET)     : {report.ReportedRid}");
    Console.WriteLine($"Каталог застосунку : {report.BaseDirectory}");
    Console.WriteLine($"Поточний каталог   : {report.CurrentDirectory}");
    Console.WriteLine($"Ціль бібліотеки    : {report.BuildNote}");
    Console.WriteLine(new string('-', 60));
    Console.WriteLine("Предметна область: Бібліотека (видання, примірники, читачі, видачі)");
    return 0;
}

if (args.Length > 1)
{
    Console.Error.WriteLine("Використання: Cli [шлях.csv|шлях.json] | --environment | --json");
    return 1;
}

string path = args.Length == 1 ? args[0] : Path.Combine("data", "sample.csv");
try
{
    string fullPath = Path.GetFullPath(path);
    if (!File.Exists(fullPath))
    {
        Console.Error.WriteLine($"Файл не знайдено: {fullPath}");
        return 1;
    }

    ImportResult<LibraryRecord> result = Path.GetExtension(fullPath).ToLowerInvariant() switch
    {
        ".csv" => BookCsvImporter.LoadCatalog(fullPath),
        ".json" => BookJsonImporter.Load(fullPath),
        _ => throw new NotSupportedException("Підтримуються файли .csv та .json")
    };
    Console.WriteLine($"Завантажено записів: {result.Items.Count}");
    foreach (var item in result.Items.Take(5))
    {
        switch (item)
        {
            case BookDto book:
                Console.WriteLine($"  {book.Id,-6} {book.Isbn,-13} {book.Title,-30} {book.Year,4}");
                break;
            case ReaderDto reader:
                Console.WriteLine($"  Читач {reader.Id}: {reader.FullName} {reader.Email}");
                break;
        }
    }

    Console.WriteLine($"Пропущено рядків: {result.Errors.Count}");
    foreach (string error in result.Errors)
        Console.WriteLine($"  ! {error}");

    int total = result.Items.Count + result.Errors.Count;
    double percent = total == 0 ? 0 : 100.0 * result.Errors.Count / total;
    Console.WriteLine($"Усього: {total} | прийнято: {result.Items.Count} | пропущено: {result.Errors.Count} | помилок: {percent:F2}%");
    return 0;
}
catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
{
    Console.Error.WriteLine($"Не вдалося прочитати файл '{path}': {ex.Message}");
    return 1;
}

internal static class StoreFactory
{
    internal static string DataPath => CliConfiguration.DataPath;

    internal static IBookStore Create(string[] args)
    {
        IBookStore store = args.Contains("--file")
            ? new FileBookStore(DataPath)
            : new InMemoryBookStore(SampleData.Copies());
        return args.Contains("--cache") ? new CachingBookStore(store) : store;
    }
}
