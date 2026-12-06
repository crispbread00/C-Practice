namespace BookingSystem.Tests;

/// <summary>
/// Fake-хранилище мероприятий.
/// </summary>
public sealed class FakeEventRepository : IEventRepository
{
    /// <summary>
    /// Существует ли мероприятие.
    /// </summary>
    public bool EventExists { get; set; } = true;

    /// <summary>
    /// Число свободных мест.
    /// </summary>
    public int AvailableSeats { get; set; } = 10;

    /// <summary>
    /// Число вызовов ReserveSeats.
    /// </summary>
    public int ReserveCallsCount { get; private set; }

    /// <summary>
    /// Число вызовов ReleaseSeats.
    /// </summary>
    public int ReleaseCallsCount { get; private set; }

    /// <summary>
    /// Число мест в последнем резервировании.
    /// </summary>
    public int LastReservedSeats { get; private set; }

    /// <summary>
    /// Число мест в последнем освобождении.
    /// </summary>
    public int LastReleasedSeats { get; private set; }

    /// <inheritdoc />
    public bool Exists(int eventId) => EventExists;

    /// <inheritdoc />
    public int GetAvailableSeats(int eventId) => AvailableSeats;

    /// <inheritdoc />
    public void ReserveSeats(int eventId, int seatsCount)
    {
        ReserveCallsCount++;
        LastReservedSeats = seatsCount;
    }

    /// <inheritdoc />
    public void ReleaseSeats(int eventId, int seatsCount)
    {
        ReleaseCallsCount++;
        LastReleasedSeats = seatsCount;
    }
}

/// <summary>
/// Fake-хранилище бронирований.
/// </summary>
public sealed class FakeBookingRepository : IBookingRepository
{
    /// <summary>
    /// Сохраненные бронирования.
    /// </summary>
    public List<Booking> SavedBookings { get; } = [];

    /// <inheritdoc />
    public void Save(Booking booking)
    {
        SavedBookings.Add(booking);
    }
}

/// <summary>
/// Fake-платежный сервис.
/// </summary>
public sealed class FakePaymentService : IPaymentService
{
    /// <summary>
    /// Результат оплаты.
    /// </summary>
    public bool ChargeResult { get; set; } = true;

    /// <summary>
    /// Исключение, которое нужно выбросить.
    /// </summary>
    public Exception? ExceptionToThrow { get; set; }

    /// <summary>
    /// Число вызовов Charge.
    /// </summary>
    public int ChargeCallsCount { get; private set; }

    /// <summary>
    /// Сумма последнего вызова Charge.
    /// </summary>
    public decimal LastAmount { get; private set; }

    /// <inheritdoc />
    public bool Charge(string customerEmail, decimal amount)
    {
        ChargeCallsCount++;
        LastAmount = amount;

        if (ExceptionToThrow is not null)
        {
            throw ExceptionToThrow;
        }

        return ChargeResult;
    }
}

/// <summary>
/// Fake-часы с заданным временем.
/// </summary>
public sealed class FakeClock : IClock
{
    /// <inheritdoc />
    public DateTimeOffset UtcNow { get; set; }
}

/// <summary>
/// Fake-генератор с заданным идентификатором.
/// </summary>
public sealed class FakeBookingIdGenerator : IBookingIdGenerator
{
    /// <summary>
    /// Идентификатор, который вернет генератор.
    /// </summary>
    public Guid Id { get; set; }

    /// <inheritdoc />
    public Guid Create() => Id;
}