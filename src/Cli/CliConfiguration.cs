using Core.Configuration;
using Microsoft.Extensions.Configuration;

internal static class CliConfiguration
{
    internal static IConfigurationRoot Build()
    {
        string env = Environment.GetEnvironmentVariable("CROSSAPP_ENVIRONMENT") ?? "Production";
        var config = new ConfigurationBuilder().SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile($"appsettings.{env}.json", optional: true)
            .AddUserSecrets(typeof(CliConfiguration).Assembly, optional: true)
            .AddEnvironmentVariables("CROSSAPP_").Build();
        return config;
    }

    internal static string DataPath
    {
        get
        {
            var config = Build();
            var options = config.Get<AppOptions>() ?? new();
            string? dataRoot = Environment.GetEnvironmentVariable("CROSSAPP_DATA_PATH");
            if (!string.IsNullOrWhiteSpace(dataRoot)) config["Storage:DataPath"] = dataRoot;
            options = config.Get<AppOptions>() ?? options;
            return options.Storage.Resolve(AppContext.BaseDirectory);
        }
    }
}
