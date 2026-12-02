using System.Collections;

namespace CollectionsSmartStack;

/// <summary>
/// Стек на базе массива с дополнительными возможностями.
/// </summary>
/// <typeparam name="T">Тип элементов стека.</typeparam>
internal class SmartStack<T> : IEnumerable<T>
{
    private const int DefaultCapacity = 4;

    private T[] _items;
    private int _count;

    /// <summary>
    /// Создает пустой стек с емкостью 4 элемента.
    /// </summary>
    public SmartStack()
    {
        _items = new T[DefaultCapacity];
    }

    /// <summary>
    /// Создает пустой стек с указанной емкостью.
    /// </summary>
    /// <param name="capacity">Начальная емкость.</param>
    public SmartStack(int capacity)
    {
        if (capacity < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(capacity),
                "Емкость не может быть отрицательной.");
        }

        _items = new T[capacity];
    }

    /// <summary>
    /// Создает стек из элементов коллекции. Последний элемент
    /// коллекции становится вершиной стека.
    /// </summary>
    /// <param name="collection">Исходная коллекция.</param>
    public SmartStack(IEnumerable<T> collection)
    {
        ArgumentNullException.ThrowIfNull(collection);

        int size = (collection is ICollection<T> sized)
            ? sized.Count
            : DefaultCapacity;

        _items = new T[size];

        foreach (T item in collection)
        {
            Push(item);
        }

        TrimToCount();
    }

    /// <summary>
    /// Количество элементов в стеке.
    /// </summary>
    public int Count => _count;

    /// <summary>
    /// Емкость стека (длина внутреннего массива).
    /// </summary>
    public int Capacity => _items.Length;

    /// <summary>
    /// Доступ к элементу по глубине: 0 - вершина,
    /// Count - 1 - основание.
    /// </summary>
    /// <param name="depth">Глубина элемента.</param>
    public T this[int depth]
    {
        get
        {
            if ((depth < 0) || (depth >= _count))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(depth),
                    "Глубина выходит за границы стека.");
            }

            return _items[_count - 1 - depth];
        }
    }

    /// <summary>
    /// Добавляет элемент на вершину стека.
    /// </summary>
    /// <param name="item">Добавляемый элемент.</param>
    public void Push(T item)
    {
        EnsureCapacity(_count + 1);
        _items[_count] = item;
        _count++;
    }

    /// <summary>
    /// Добавляет элементы коллекции на вершину стека.
    /// Последний элемент коллекции станет вершиной.
    /// </summary>
    /// <param name="collection">Добавляемая коллекция.</param>
    public void PushRange(IEnumerable<T> collection)
    {
        ArgumentNullException.ThrowIfNull(collection);

        if (collection is ICollection<T> sized)
        {
            EnsureCapacity(_count + sized.Count);
        }

        foreach (T item in collection)
        {
            Push(item);
        }
    }

    /// <summary>
    /// Удаляет элемент с вершины стека и возвращает его.
    /// </summary>
    /// <returns>Элемент с вершины стека.</returns>
    public T Pop()
    {
        if (_count == 0)
        {
            throw new InvalidOperationException("Стек пуст.");
        }

        _count--;

        T item = _items[_count];

        // Clear the cell to avoid keeping the object alive.
        _items[_count] = default!;

        return item;
    }

    /// <summary>
    /// Возвращает элемент с вершины стека без удаления.
    /// </summary>
    /// <returns>Элемент с вершины стека.</returns>
    public T Peek()
    {
        if (_count == 0)
        {
            throw new InvalidOperationException("Стек пуст.");
        }

        return _items[_count - 1];
    }

    /// <summary>
    /// Проверяет наличие элемента в стеке.
    /// </summary>
    /// <param name="item">Искомый элемент.</param>
    /// <returns>True, если элемент найден.</returns>
    public bool Contains(T item)
    {
        EqualityComparer<T> comparer =
            EqualityComparer<T>.Default;

        for (var i = 0; i < _count; i++)
        {
            if (comparer.Equals(_items[i], item))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Обходит стек от вершины к основанию.
    /// </summary>
    /// <returns>Перечислитель элементов.</returns>
    public IEnumerator<T> GetEnumerator()
    {
        for (var i = _count - 1; i >= 0; i--)
        {
            yield return _items[i];
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private void EnsureCapacity(int required)
    {
        if (required <= _items.Length)
        {
            return;
        }

        int newCapacity = (_items.Length == 0)
            ? DefaultCapacity
            : _items.Length;

        while (newCapacity < required)
        {
            newCapacity *= 2;
        }

        var newItems = new T[newCapacity];

        Array.Copy(_items, newItems, _count);
        _items = newItems;
    }

    private void TrimToCount()
    {
        if (_items.Length == _count)
        {
            return;
        }

        var trimmed = new T[_count];

        Array.Copy(_items, trimmed, _count);
        _items = trimmed;
    }
}