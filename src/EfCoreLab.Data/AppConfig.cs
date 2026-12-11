using Microsoft.Extensions.Configuration;

namespace EfCoreLab.Data;

public static class AppConfig
{
    private static readonly Lazy<IConfigurationRoot> Configuration = new(BuildConfiguration);

    public static string ConnectionString =>
        Configuration.Value.GetConnectionString("Postgres")
        ?? throw new InvalidOperationException(
            "В appsettings.json не найдена строка подключения ConnectionStrings:Postgres");

    private static IConfigurationRoot BuildConfiguration()
    {
        var basePath = FindProjectDirectory();

        return new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .AddEnvironmentVariables()
            .Build();
    }

    private static string FindProjectDirectory()
    {
        foreach (var start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
        {
            var dir = new DirectoryInfo(start);
            while (dir is not null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "appsettings.json")))
                    return dir.FullName;
                dir = dir.Parent;
            }
        }

        throw new FileNotFoundException(
            "appsettings.json не найден. Файл должен лежать в корне решения либо быть скопирован в каталог сборки.");
    }
}