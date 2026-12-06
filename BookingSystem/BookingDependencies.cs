namespace BookingSystem;

/// <summary>
/// Хранилище мероприятий.
/// </summary>
public interface IEventRepository
{
    /// <summary>
    /// Проверяет существование мероприятия.
    /// </summary>
    /// <param name="eventId">Номер мероприятия.</param>
    /// <returns>True, если мероприятие существует.</returns>
    bool Exists(int eventId);

    /// <summary>
    /// Возвращает число свободных мест.
    /// </summary>
    /// <param name="eventId">Номер мероприятия.</param>
    /// <returns>Число свободных мест.</returns>
    int GetAvailableSeats(int eventId);

    /// <summary>
    /// Резервирует места.
    /// </summary>
    /// <param name="eventId">Номер мероприятия.</param>
    /// <param name="seatsCount">Число мест.</param>
    void ReserveSeats(int eventId, int seatsCount);

    /// <summary>
    /// Освобождает места.
    /// </summary>
    /// <param name="eventId">Номер мероприятия.</param>
    /// <param name="seatsCount">Число мест.</param>
    void ReleaseSeats(int eventId, int seatsCount);
}

/// <summary>
/// Хранилище бронирований.
/// </summary>
public interface IBookingRepository
{
    /// <summary>
    /// Сохраняет бронирование.
    /// </summary>
    /// <param name="booking">Бронирование.</param>
    void Save(Booking booking);
}

/// <summary>
/// Платежный сервис.
/// </summary>
public interface IPaymentService
{
    /// <summary>
    /// Списывает оплату.
    /// </summary>
    /// <param name="customerEmail">Почта клиента.</param>
    /// <param name="amount">Сумма.</param>
    /// <returns>True, если оплата прошла.</returns>
    bool Charge(string customerEmail, decimal amount);
}

/// <summary>
/// Источник текущего времени.
/// </summary>
public interface IClock
{
    /// <summary>
    /// Текущее время UTC.
    /// </summary>
    DateTimeOffset UtcNow { get; }
}

/// <summary>
/// Генератор идентификаторов бронирований.
/// </summary>
public interface IBookingIdGenerator
{
    /// <summary>
    /// Создает новый идентификатор.
    /// </summary>
    /// <returns>Идентификатор.</returns>
    Guid Create();
}