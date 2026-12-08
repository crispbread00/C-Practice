using DatabaseCrudUtility.Models;
using DatabaseCrudUtility.Repositories;
using Microsoft.Data.SqlClient;

namespace DatabaseCrudUtility;

/// <summary>
/// Консольное меню операций CRUD над игроками.
/// </summary>
internal sealed class ConsoleApp
{
    private readonly IPlayerRepository _adoRepository;
    private readonly IPlayerRepository _efRepository;

    /// <summary>
    /// Создает приложение с двумя способами доступа к БД.
    /// </summary>
    /// <param name="connectionString">Подключение к БД.</param>
    public ConsoleApp(string connectionString)
    {
        _adoRepository = new AdoPlayerRepository(
     connectionString); ;
        _efRepository = new EfPlayerRepository(connectionString);
    }

    /// <summary>
    /// Запускает главное меню.
    /// </summary>
    /// <returns>Задача работы меню.</returns>
    public async Task RunAsync()
    {
        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine();
            Console.WriteLine("Способ доступа к данным:");
            Console.WriteLine("1. ADO.NET");
            Console.WriteLine("2. Entity Framework");
            Console.WriteLine("0. Выход");

            string choice = ConsoleInput.ReadLine("Выбор: ");

            switch (choice)
            {
                case "1":
                    await RunPlayerMenuAsync(
                        "ADO.NET",
                        _adoRepository);
                    break;
                case "2":
                    await RunPlayerMenuAsync(
                        "Entity Framework",
                        _efRepository);
                    break;
                case "0":
                    isRunning = false;
                    break;
                default:
                    Console.WriteLine("Неизвестная команда.");
                    break;
            }
        }
    }

    private static async Task RunPlayerMenuAsync(
        string title,
        IPlayerRepository repository)
    {
        bool isRunning = true;

        while (isRunning)
        {
            PrintPlayerMenu(title);

            string choice = ConsoleInput.ReadLine("Выбор: ");

            try
            {
                isRunning = await ExecuteAsync(repository, choice);
            }
            catch (SqlException ex)
            {
                Console.WriteLine(
    $"Ошибка БД: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }

    private static void PrintPlayerMenu(string title)
    {
        Console.WriteLine();
        Console.WriteLine($"Игроки ({title}):");
        Console.WriteLine("1. Показать всех");
        Console.WriteLine("2. Найти по Id");
        Console.WriteLine("3. Добавить");
        Console.WriteLine("4. Изменить");
        Console.WriteLine("5. Удалить");
        Console.WriteLine("0. Назад");
    }

    private static async Task<bool> ExecuteAsync(
        IPlayerRepository repository,
        string choice)
    {
        switch (choice)
        {
            case "1":
                await ShowAllAsync(repository);

                return true;
            case "2":
                await ShowByIdAsync(repository);

                return true;
            case "3":
                await AddAsync(repository);

                return true;
            case "4":
                await ChangeAsync(repository);

                return true;
            case "5":
                await RemoveAsync(repository);

                return true;
            case "0":
                return false;
            default:
                Console.WriteLine("Неизвестная команда.");

                return true;
        }
    }

    private static async Task ShowAllAsync(
        IPlayerRepository repository)
    {
        IReadOnlyList<Player> players =
            await repository.GetAllAsync();

        if (players.Count == 0)
        {
            Console.WriteLine("Игроков нет.");

            return;
        }

        foreach (Player player in players)
        {
            PrintPlayer(player);
        }
    }

    private static async Task ShowByIdAsync(
        IPlayerRepository repository)
    {
        int playerId = ConsoleInput.ReadInt("Id игрока: ");
        Player? player = await repository.GetByIdAsync(playerId);

        if (player is null)
        {
            Console.WriteLine("Игрок не найден.");

            return;
        }

        PrintPlayer(player);
    }

    private static async Task AddAsync(
        IPlayerRepository repository)
    {
        string nickname = ConsoleInput.ReadRequired(
            "Ник: ",
            Player.NicknameMaxLength);
        string email = ConsoleInput.ReadEmail(
            Player.EmailMaxLength);
        bool isActive = ConsoleInput.ReadYesNo(
            "Активен (д/н): ");

        var player = new Player
        {
            Nickname = nickname,
            Email = email,
            RegisteredAt = DateTime.Now,
            IsActive = isActive,
        };

        int playerId = await repository.CreateAsync(player);

        Console.WriteLine($"Игрок добавлен, Id = {playerId}.");
    }

    private static async Task ChangeAsync(
        IPlayerRepository repository)
    {
        int playerId = ConsoleInput.ReadInt("Id игрока: ");
        Player? player = await repository.GetByIdAsync(playerId);

        if (player is null)
        {
            Console.WriteLine("Игрок не найден.");

            return;
        }

        player.Nickname = ConsoleInput.ReadRequired(
            "Новый ник: ",
            Player.NicknameMaxLength);
        player.Email = ConsoleInput.ReadEmail(
            Player.EmailMaxLength);
        player.IsActive = ConsoleInput.ReadYesNo(
            "Активен (д/н): ");

        bool isUpdated = await repository.UpdateAsync(player);

        Console.WriteLine(
            isUpdated ? "Игрок изменен." : "Игрок не найден.");
    }

    private static async Task RemoveAsync(
        IPlayerRepository repository)
    {
        int playerId = ConsoleInput.ReadInt("Id игрока: ");
        bool isDeleted = await repository.DeleteAsync(playerId);

        Console.WriteLine(
            isDeleted ? "Игрок удален." : "Игрок не найден.");
    }

    private static void PrintPlayer(Player player)
    {
        string status = player.IsActive
    ? "активен"
    : "неактивен";
        string registered =
            player.RegisteredAt.ToString("dd.MM.yyyy HH:mm");

        Console.WriteLine(
            $"#{player.PlayerId} {player.Nickname} | "
            + $"{player.Email} | {registered} | {status}");
    }
}