using Microsoft.Extensions.Configuration;

namespace DatabaseCrudUtility;

/// <summary>
/// Читает настройки из appsettings.json.
/// </summary>
internal static class AppSettings
{
    private const string ConnectionName = "GameLibrary";

    /// <summary>
    /// Возвращает строку подключения из конфигурации.
    /// </summary>
    /// <returns>Строка подключения.</returns>
    public static string GetConnectionString()
    {
        IConfigurationRoot configuration =
            new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

        string? connectionString =
            configuration.GetConnectionString(ConnectionName);

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Не найдена строка подключения GameLibrary.");
        }

        return connectionString;
    }
}