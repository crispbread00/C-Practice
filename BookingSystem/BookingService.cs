namespace BookingSystem;

/// <summary>
/// Создает бронирования мероприятий.
/// </summary>
public sealed class BookingService
{
    private const int MinSeats = 1;
    private const int MaxSeats = 10;

    private readonly IEventRepository _eventRepository;
    private readonly IBookingRepository _bookingRepository;
    private readonly IPaymentService _paymentService;
    private readonly IClock _clock;
    private readonly IBookingIdGenerator _idGenerator;

    /// <summary>
    /// Создает сервис с указанными зависимостями.
    /// </summary>
    /// <param name="eventRepository">Мероприятия.</param>
    /// <param name="bookingRepository">Бронирования.</param>
    /// <param name="paymentService">Оплата.</param>
    /// <param name="clock">Часы.</param>
    /// <param name="idGenerator">Генератор номеров.</param>
    public BookingService(
        IEventRepository eventRepository,
        IBookingRepository bookingRepository,
        IPaymentService paymentService,
        IClock clock,
        IBookingIdGenerator idGenerator)
    {
        ArgumentNullException.ThrowIfNull(eventRepository);
        ArgumentNullException.ThrowIfNull(bookingRepository);
        ArgumentNullException.ThrowIfNull(paymentService);
        ArgumentNullException.ThrowIfNull(clock);
        ArgumentNullException.ThrowIfNull(idGenerator);

        _eventRepository = eventRepository;
        _bookingRepository = bookingRepository;
        _paymentService = paymentService;
        _clock = clock;
        _idGenerator = idGenerator;
    }

    /// <summary>
    /// Создает бронирование и выполняет оплату.
    /// </summary>
    /// <param name="request">Запрос на бронирование.</param>
    /// <returns>Сохраненное бронирование.</returns>
    public Booking CreateBooking(BookingRequest request)
    {
        ValidateRequest(request);

        if (!_eventRepository.Exists(request.EventId))
        {
            throw new InvalidOperationException(
                $"Мероприятие {request.EventId} не найдено.");
        }

        int availableSeats = _eventRepository.GetAvailableSeats(
            request.EventId);

        if (availableSeats < request.SeatsCount)
        {
            throw new InvalidOperationException(
                "Недостаточно свободных мест.");
        }

        decimal totalAmount =
            request.SeatsCount * request.PricePerSeat;
        Guid bookingId = _idGenerator.Create();
        DateTimeOffset createdAt = _clock.UtcNow;

        _eventRepository.ReserveSeats(
            request.EventId,
            request.SeatsCount);

        bool isPaid;

        try
        {
            isPaid = _paymentService.Charge(
                request.CustomerEmail,
                totalAmount);
        }
        catch (Exception ex)
            when (ex is not OutOfMemoryException)
        {
            // Release the seats and rethrow the original error.
            ReleaseSeats(request);

            throw;
        }

        BookingStatus status = BookingStatus.Confirmed;

        if (!isPaid)
        {
            ReleaseSeats(request);
            status = BookingStatus.PaymentFailed;
        }

        var booking = new Booking(
            bookingId,
            request.EventId,
            request.CustomerEmail,
            request.SeatsCount,
            totalAmount,
            createdAt,
            status);

        _bookingRepository.Save(booking);

        return booking;
    }

    private static void ValidateRequest(BookingRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.EventId <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(request),
                "Номер мероприятия должен быть больше 0.");
        }

        if (string.IsNullOrWhiteSpace(request.CustomerEmail)
            || (!request.CustomerEmail.Contains('@')))
        {
            throw new ArgumentException(
                "Почта пустая или без символа @.",
                nameof(request));
        }

        if ((request.SeatsCount < MinSeats)
            || (request.SeatsCount > MaxSeats))
        {
            throw new ArgumentOutOfRangeException(
                nameof(request),
                "Мест должно быть от 1 до 10.");
        }

        if (request.PricePerSeat <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(request),
                "Цена места должна быть больше 0.");
        }
    }

    private void ReleaseSeats(BookingRequest request)
    {
        _eventRepository.ReleaseSeats(
            request.EventId,
            request.SeatsCount);
    }
}