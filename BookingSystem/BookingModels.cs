namespace BookingSystem;

/// <summary>
/// Статус бронирования.
/// </summary>
public enum BookingStatus
{
    /// <summary>
    /// Бронирование подтверждено.
    /// </summary>
    Confirmed,

    /// <summary>
    /// Оплата не прошла.
    /// </summary>
    PaymentFailed,
}

/// <summary>
/// Запрос на бронирование.
/// </summary>
/// <param name="EventId">Номер мероприятия.</param>
/// <param name="CustomerEmail">Почта клиента.</param>
/// <param name="SeatsCount">Число мест.</param>
/// <param name="PricePerSeat">Цена одного места.</param>
public sealed record BookingRequest(
    int EventId,
    string CustomerEmail,
    int SeatsCount,
    decimal PricePerSeat);

/// <summary>
/// Бронирование.
/// </summary>
/// <param name="Id">Идентификатор.</param>
/// <param name="EventId">Номер мероприятия.</param>
/// <param name="CustomerEmail">Почта клиента.</param>
/// <param name="SeatsCount">Число мест.</param>
/// <param name="TotalAmount">Итоговая сумма.</param>
/// <param name="CreatedAt">Время создания.</param>
/// <param name="Status">Статус.</param>
public sealed record Booking(
    Guid Id,
    int EventId,
    string CustomerEmail,
    int SeatsCount,
    decimal TotalAmount,
    DateTimeOffset CreatedAt,
    BookingStatus Status);