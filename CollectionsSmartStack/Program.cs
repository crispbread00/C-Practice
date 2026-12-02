using System.Text;
using CollectionsSmartStack;

Console.OutputEncoding = Encoding.UTF8;

var stack = new SmartStack<int>();

for (var i = 1; i <= 5; i++)
{
    stack.Push(i);
}

Console.WriteLine("После Push 1..5:");
PrintState(stack);

Console.WriteLine($"Peek: {stack.Peek()}");
Console.WriteLine($"Pop: {stack.Pop()}");
PrintState(stack);

int[] numbers = [10, 20, 30];

stack.PushRange(numbers);
Console.WriteLine("После PushRange 10, 20, 30:");
PrintState(stack);

Console.WriteLine($"Contains 20: {stack.Contains(20)}");
Console.WriteLine($"Contains 99: {stack.Contains(99)}");
Console.WriteLine($"stack[0]: {stack[0]}");
Console.WriteLine($"stack[6]: {stack[6]}");

var letters = new SmartStack<string>(["a", "b", "c"]);
string letterItems = string.Join(", ", letters);

Console.WriteLine($"Из коллекции (сверху вниз): {letterItems}");
Console.WriteLine($"Capacity: {letters.Capacity}");

var emptyStack = new SmartStack<int>();

try
{
    emptyStack.Pop();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Ошибка: {ex.Message}");
}

try
{
    Console.WriteLine(stack[100]);
}
catch (ArgumentOutOfRangeException)
{
    Console.WriteLine("Ошибка: индекс за границами стека.");
}

static void PrintState(SmartStack<int> smartStack)
{
    string items = string.Join(", ", smartStack);

    Console.WriteLine(
        $"Count: {smartStack.Count}, "
        + $"Capacity: {smartStack.Capacity}");
    Console.WriteLine($"Сверху вниз: {items}");
}