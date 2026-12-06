using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BookingSystem.Tests;

/// <summary>
/// Тесты сервиса бронирования.
/// </summary>
[TestClass]
public sealed class BookingServiceTests
{
    private const int ExistingEventId = 1;
    private const string CustomerEmail = "user@example.com";

    private static readonly Guid s_bookingId =
        Guid.Parse("11111111-1111-1111-1111-111111111111");

    private static readonly DateTimeOffset s_now =
        new(2026, 1, 15, 10, 0, 0, TimeSpan.Zero);

    // The fields are assigned in Setup before every test.
    private FakeEventRepository _eventRepository = null!;
    private FakeBookingRepository _bookingRepository = null!;
    private FakePaymentService _paymentService = null!;
    private FakeClock _clock = null!;
    private FakeBookingIdGenerator _idGenerator = null!;
    private BookingService _bookingService = null!;

    /// <summary>
    /// Создает новые fake-объекты и сервис.
    /// </summary>
    [TestInitialize]
    public void Setup()
    {
        _eventRepository = new FakeEventRepository();
        _bookingRepository = new FakeBookingRepository();
        _paymentService = new FakePaymentService();
        _clock = new FakeClock { UtcNow = s_now };
        _idGenerator = new FakeBookingIdGenerator
        {
            Id = s_bookingId,
        };

        _bookingService = new BookingService(
            _eventRepository,
            _bookingRepository,
            _paymentService,
            _clock,
            _idGenerator);
    }

    /// <summary>
    /// Успех: возвращается корректное бронирование.
    /// </summary>
    [TestMethod]
    public void CreateBooking_Success_ReturnsBooking()
    {
        // Arrange.
        BookingRequest request = CreateRequest(2, 500m);

        // Act.
        Booking booking = _bookingService.CreateBooking(request);

        // Assert.
        Assert.AreEqual(s_bookingId, booking.Id);
        Assert.AreEqual(s_now, booking.CreatedAt);
        Assert.AreEqual(2, booking.SeatsCount);
        Assert.AreEqual(1000m, booking.TotalAmount);
        Assert.AreEqual(BookingStatus.Confirmed, booking.Status);
    }

    /// <summary>
    /// Успех: места зарезервированы.
    /// </summary>
    [TestMethod]
    public void CreateBooking_Success_ReservesSeats()
    {
        // Arrange.
        BookingRequest request = CreateRequest(2, 500m);

        // Act.
        _bookingService.CreateBooking(request);

        // Assert.
        Assert.AreEqual(1, _eventRepository.ReserveCallsCount);
        Assert.AreEqual(2, _eventRepository.LastReservedSeats);
    }

    /// <summary>
    /// Успех: оплата вызвана с правильной суммой.
    /// </summary>
    [TestMethod]
    public void CreateBooking_Success_ChargesTotalAmount()
    {
        // Arrange.
        BookingRequest request = CreateRequest(2, 500m);

        // Act.
        _bookingService.CreateBooking(request);

        // Assert.
        Assert.AreEqual(1, _paymentService.ChargeCallsCount);
        Assert.AreEqual(1000m, _paymentService.LastAmount);
    }

    /// <summary>
    /// Успех: бронирование сохранено.
    /// </summary>
    [TestMethod]
    public void CreateBooking_Success_SavesBooking()
    {
        // Arrange.
        BookingRequest request = CreateRequest(2, 500m);

        // Act.
        Booking booking = _bookingService.CreateBooking(request);

        // Assert.
        int savedCount = _bookingRepository.SavedBookings.Count;
        Booking saved = _bookingRepository.SavedBookings[0];

        Assert.AreEqual(1, savedCount);
        Assert.AreEqual(booking, saved);
    }

    /// <summary>
    /// Отказ оплаты: статус PaymentFailed.
    /// </summary>
    [TestMethod]
    public void CreateBooking_PaymentFails_ReturnsFailedStatus()
    {
        // Arrange.
        _paymentService.ChargeResult = false;
        BookingRequest request = CreateRequest(2, 500m);

        // Act.
        Booking booking = _bookingService.CreateBooking(request);

        // Assert.
        Assert.AreEqual(
            BookingStatus.PaymentFailed,
            booking.Status);
    }

    /// <summary>
    /// Отказ оплаты: бронирование сохранено.
    /// </summary>
    [TestMethod]
    public void CreateBooking_PaymentFails_SavesBooking()
    {
        // Arrange.
        _paymentService.ChargeResult = false;
        BookingRequest request = CreateRequest(2, 500m);

        // Act.
        _bookingService.CreateBooking(request);

        // Assert.
        int savedCount = _bookingRepository.SavedBookings.Count;
        Booking saved = _bookingRepository.SavedBookings[0];

        Assert.AreEqual(1, savedCount);
        Assert.AreEqual(
            BookingStatus.PaymentFailed,
            saved.Status);
    }

    /// <summary>
    /// Отказ оплаты: резерв освобожден.
    /// </summary>
    [TestMethod]
    public void CreateBooking_PaymentFails_ReleasesReservedSeats()
    {
        // Arrange.
        _paymentService.ChargeResult = false;
        BookingRequest request = CreateRequest(2, 500m);

        // Act.
        _bookingService.CreateBooking(request);

        // Assert.
        Assert.AreEqual(1, _eventRepository.ReserveCallsCount);
        Assert.AreEqual(1, _eventRepository.ReleaseCallsCount);
        Assert.AreEqual(2, _eventRepository.LastReleasedSeats);
    }

    /// <summary>
    /// Исключение оплаты: пробрасывается исходное.
    /// </summary>
    [TestMethod]
    public void CreateBooking_PaymentThrows_Rethrows()
    {
        // Arrange.
        var expected = new InvalidOperationException("Gateway.");
        _paymentService.ExceptionToThrow = expected;
        BookingRequest request = CreateRequest(2, 500m);

        // Act.
        InvalidOperationException actual =
            Assert.ThrowsExactly<InvalidOperationException>(
                () => _bookingService.CreateBooking(request));

        // Assert.
        Assert.AreSame(expected, actual);
    }

    /// <summary>
    /// Исключение оплаты: места освобождены.
    /// </summary>
    [TestMethod]
    public void CreateBooking_PaymentThrows_ReleasesSeats()
    {
        // Arrange.
        _paymentService.ExceptionToThrow =
            new InvalidOperationException("Gateway.");
        BookingRequest request = CreateRequest(2, 500m);

        // Act.
        Assert.ThrowsExactly<InvalidOperationException>(
            () => _bookingService.CreateBooking(request));

        // Assert.
        Assert.AreEqual(1, _eventRepository.ReleaseCallsCount);
        Assert.AreEqual(2, _eventRepository.LastReleasedSeats);
    }

    /// <summary>
    /// Исключение оплаты: бронирование не сохранено.
    /// </summary>
    [TestMethod]
    public void CreateBooking_PaymentThrows_DoesNotSave()
    {
        // Arrange.
        _paymentService.ExceptionToThrow =
            new InvalidOperationException("Gateway.");
        BookingRequest request = CreateRequest(2, 500m);

        // Act.
        Assert.ThrowsExactly<InvalidOperationException>(
            () => _bookingService.CreateBooking(request));

        // Assert.
        int savedCount = _bookingRepository.SavedBookings.Count;

        Assert.AreEqual(0, savedCount);
    }

    /// <summary>
    /// Неверное число мест: запрос отклоняется.
    /// </summary>
    /// <param name="seatsCount">Число мест.</param>
    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    [DataRow(11)]
    [DataRow(100)]
    public void CreateBooking_InvalidSeats_RejectsRequest(
        int seatsCount)
    {
        // Arrange.
        BookingRequest request = CreateRequest(seatsCount, 100m);

        // Act.
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => _bookingService.CreateBooking(request));

        // Assert.
        AssertNoExternalActions();
    }

    /// <summary>
    /// Мероприятие не найдено: запрос отклоняется.
    /// </summary>
    [TestMethod]
    public void CreateBooking_EventNotFound_RejectsRequest()
    {
        // Arrange.
        _eventRepository.EventExists = false;
        BookingRequest request = CreateRequest(2, 500m);

        // Act.
        Assert.ThrowsExactly<InvalidOperationException>(
            () => _bookingService.CreateBooking(request));

        // Assert.
        AssertNoExternalActions();
    }

    /// <summary>
    /// Мест не хватает: запрос отклоняется.
    /// </summary>
    [TestMethod]
    public void CreateBooking_NotEnoughSeats_RejectsRequest()
    {
        // Arrange.
        _eventRepository.AvailableSeats = 1;
        BookingRequest request = CreateRequest(2, 500m);

        // Act.
        Assert.ThrowsExactly<InvalidOperationException>(
            () => _bookingService.CreateBooking(request));

        // Assert.
        AssertNoExternalActions();
    }

    /// <summary>
    /// Расчет суммы для разных комбинаций.
    /// </summary>
    /// <param name="seatsCount">Число мест.</param>
    /// <param name="pricePerSeat">Цена места.</param>
    /// <param name="expectedTotal">Ожидаемая сумма.</param>
    [TestMethod]
    [DataRow(1, 100, 100)]
    [DataRow(2, 500, 1000)]
    [DataRow(3, 1250, 3750)]
    public void CreateBooking_VariousSeats_CalculatesTotal(
        int seatsCount,
        int pricePerSeat,
        int expectedTotal)
    {
        // Arrange.
        decimal price = pricePerSeat;
        decimal expected = expectedTotal;
        BookingRequest request = CreateRequest(
            seatsCount,
            price);

        // Act.
        Booking booking = _bookingService.CreateBooking(request);

        // Assert.
        Assert.AreEqual(expected, booking.TotalAmount);
    }

    private static BookingRequest CreateRequest(
        int seatsCount,
        decimal pricePerSeat)
    {
        return new BookingRequest(
            ExistingEventId,
            CustomerEmail,
            seatsCount,
            pricePerSeat);
    }

    private void AssertNoExternalActions()
    {
        int savedCount = _bookingRepository.SavedBookings.Count;

        Assert.AreEqual(0, _eventRepository.ReserveCallsCount);
        Assert.AreEqual(0, _eventRepository.ReleaseCallsCount);
        Assert.AreEqual(0, _paymentService.ChargeCallsCount);
        Assert.AreEqual(0, savedCount);
    }
}