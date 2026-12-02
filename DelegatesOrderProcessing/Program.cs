using System.Text;
using DelegatesOrderProcessing;

Console.OutputEncoding = Encoding.UTF8;

OrderItem[] items =
[
    new OrderItem("Ноутбук", 50000m, 1),
    new OrderItem("Мышь", 1500m, 2),
    new OrderItem("Чехол", 700m, 3),
    new OrderItem("Подарочная карта", 1000m, 1),
];

// Multicast delegate: log to the console and to memory.
var journal = new List<string>();
Action<string> log = WriteToConsole;
log += journal.Add;

// Closure: the lambda below reads discountPercent.
decimal discountPercent = 10m;

// Static lambda: no outer state is needed.
Predicate<OrderItem> shouldProcess = static item =>
    !item.Name.StartsWith(
        "Подарочная",
        StringComparison.Ordinal);

Func<decimal, decimal> transformPrice = price =>
    Math.Round(price * (1 - (discountPercent / 100m)), 2);

ItemTotalCalculator calculateItemTotal =
    static (item, price) => price * item.Quantity;

var processor = new OrderProcessor();
int notifications = 0;

// Handlers are stored in variables to allow unsubscribing.
EventHandler<OrderProcessedEventArgs> printHandler = (_, args) =>
    Console.WriteLine(
        $"[Событие] Заказ {args.OrderId}: "
        + $"{args.Total:F2} руб., "
        + $"позиций: {args.ProcessedItemsCount}.");

EventHandler<OrderProcessedEventArgs> faultyHandler = (_, _) =>
    throw new InvalidOperationException("Сбой обработчика.");

EventHandler<OrderProcessedEventArgs> countHandler = (_, _) =>
    notifications++;

processor.OrderProcessed += printHandler;
processor.OrderProcessed += faultyHandler;
processor.OrderProcessed += countHandler;

// The second handler throws on purpose.
Console.WriteLine("=== Заказ 1 (скидка 10%) ===");

try
{
    processor.Process(
        1,
        items,
        shouldProcess,
        transformPrice,
        calculateItemTotal,
        log);
}
catch (AggregateException ex)
{
    Console.WriteLine(
        $"Ошибок в обработчиках: {ex.InnerExceptions.Count}");

    foreach (Exception inner in ex.InnerExceptions)
    {
        Console.WriteLine($" - {inner.Message}");
    }
}

processor.OrderProcessed -= faultyHandler;
discountPercent = 20m;

Console.WriteLine();
Console.WriteLine("=== Заказ 2 (скидка 20%) ===");

decimal secondTotal = processor.Process(
    2,
    items,
    shouldProcess,
    transformPrice,
    calculateItemTotal,
    log);

Console.WriteLine($"Возвращено: {secondTotal:F2}");
Console.WriteLine($"Уведомлений подсчитано: {notifications}");
Console.WriteLine($"Записей в журнале: {journal.Count}");

Console.WriteLine();
Console.WriteLine("=== Некорректный заказ ===");

OrderItem[] badItems = [new OrderItem("Брак", -5m, 1)];

try
{
    processor.Process(
        3,
        badItems,
        shouldProcess,
        transformPrice,
        calculateItemTotal);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Ошибка: {ex.Message}");
}

static void WriteToConsole(string message)
{
    Console.WriteLine($"[LOG] {message}");
}