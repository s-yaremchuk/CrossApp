namespace Core.Configuration;

public sealed class AppOptions
{
    public StorageOptions Storage { get; init; } = new();
    public string EnvironmentName { get; init; } = "Production";
}
public sealed class StorageOptions
{
    public string DataPath { get; init; } = "data";
    public string FileName { get; init; } = "catalog.json";
    public string Resolve(string baseDirectory)
    {
        var root = Path.IsPathRooted(DataPath) ? DataPath : Path.Combine(baseDirectory, DataPath);
        return Path.GetFullPath(Path.Combine(root, FileName));
    }
}
