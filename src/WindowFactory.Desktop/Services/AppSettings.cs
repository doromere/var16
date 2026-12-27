using System.Text.Json;
using Microsoft.Data.Sqlite;

namespace WindowFactory.Desktop.Services;

/// <summary>
/// Настройки БД: провайдер (Sqlite / MySql) и строка подключения.
/// Читаются из переменных окружения WINDOWFACTORY_DB_PROVIDER / WINDOWFACTORY_DB либо из appsettings.json.
/// </summary>
public static class AppSettings
{
    public const string EnvVariable = "WINDOWFACTORY_DB";
    public const string ProviderEnvVariable = "WINDOWFACTORY_DB_PROVIDER";

    public static string Provider
    {
        get
        {
            var env = Environment.GetEnvironmentVariable(ProviderEnvVariable);
            if (!string.IsNullOrWhiteSpace(env)) return env.Trim();
            try
            {
                var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
                using var doc = JsonDocument.Parse(File.ReadAllText(path));
                if (doc.RootElement.TryGetProperty("Database", out var dbSection) &&
                    dbSection.TryGetProperty("Provider", out var provider) &&
                    !string.IsNullOrWhiteSpace(provider.GetString()))
                {
                    return provider.GetString()!.Trim();
                }
            }
            catch
            {
                // Fallback below
            }
            return "MySql";
        }
    }

    public static bool IsSqlite =>
        string.Equals(Provider, "Sqlite", StringComparison.OrdinalIgnoreCase);

    public static string ConnectionString
    {
        get
        {
            var raw = ReadRawConnectionString();
            return IsSqlite ? ResolveSqliteConnectionString(raw) : raw;
        }
    }

    private static string ReadRawConnectionString()
    {
        var env = Environment.GetEnvironmentVariable(EnvVariable);
        if (!string.IsNullOrWhiteSpace(env)) return env;
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            using var doc = JsonDocument.Parse(File.ReadAllText(path));
            return doc.RootElement.GetProperty("ConnectionStrings").GetProperty("Default").GetString()!;
        }
        catch
        {
            return IsSqlite
                ? "Data Source=window_factory.db"
                : "Server=localhost;Port=3306;Database=window_factory;User=root;Password=;CharSet=utf8mb4;";
        }
    }

    /// <summary>
    /// Преобразует относительный путь Data Source (например, window_factory.db) в путь рядом с исполняемым файлом.
    /// </summary>
    private static string ResolveSqliteConnectionString(string raw)
    {
        var builder = new SqliteConnectionStringBuilder(raw);
        if (!string.IsNullOrWhiteSpace(builder.DataSource) &&
            builder.DataSource != ":memory:" &&
            !Path.IsPathRooted(builder.DataSource))
        {
            builder.DataSource = Path.Combine(AppContext.BaseDirectory, builder.DataSource);
        }
        builder.ForeignKeys = true;
        return builder.ToString();
    }
}
