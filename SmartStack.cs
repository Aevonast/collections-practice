using System.Collections;

namespace Practice.Collections;

/// <summary>Стек с динамическим массивом и доступом по глубине.</summary>
public sealed class SmartStack<T> : IEnumerable<T>
{
	/// <summary>Ёмкость пустого стека при создании без параметров.</summary>
	private const int DefaultCapacity = 4;

	/// <summary>Хранилище с вершиной в конце занятой части массива.</summary>
	private T[] _items;

	/// <summary>Версия содержимого для проверки при перечислении.</summary>
	private int _version;

	/// <summary>Создаёт пустой стек ёмкостью четыре элемента.</summary>
	public SmartStack()
		: this(DefaultCapacity)
	{
	}

	/// <summary>Создаёт пустой стек указанной ёмкости.</summary>
	public SmartStack(int capacity)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(capacity);
		_items = new T[capacity];
	}

	/// <summary>Копирует последовательность, помещая её последний элемент на вершину.</summary>
	public SmartStack(IEnumerable<T> items)
		: this(0)
	{
		ArgumentNullException.ThrowIfNull(items);

		foreach (T item in items)
		{
			Push(item);
		}

		Array.Resize(ref _items, Count);
	}

	/// <summary>Количество элементов в стеке.</summary>
	public int Count { get; private set; }

	/// <summary>Количество элементов, которое вмещает текущий массив.</summary>
	public int Capacity => _items.Length;

	/// <summary>Получает или заменяет элемент на указанной глубине от вершины.</summary>
	public T this[int depth]
	{
		get => _items[GetIndexAtDepth(depth)];
		set
		{
			_items[GetIndexAtDepth(depth)] = value;
			_version++;
		}
	}

	/// <summary>Добавляет один элемент на вершину.</summary>
	public void Push(T item)
	{
		EnsureCapacity(Count + 1);
		_items[Count] = item;
		Count++;
		_version++;
	}

	/// <summary>Добавляет всю последовательность с последним элементом на вершине.</summary>
	public void PushRange(IEnumerable<T> items)
	{
		var additions = new SmartStack<T>(items);

		if (additions.Count == 0)
		{
			return;
		}

		int updatedCount = checked(Count + additions.Count);
		EnsureCapacity(updatedCount);
		Array.Copy(additions._items, 0, _items, Count, additions.Count);
		Count = updatedCount;
		_version++;
	}

	/// <summary>Снимает и возвращает элемент с вершины.</summary>
	public T Pop()
	{
		T item = Peek();
		Count--;
		_items[Count] = default!;
		_version++;
		return item;
	}

	/// <summary>Возвращает элемент с вершины.</summary>
	public T Peek()
	{
		if (Count == 0)
		{
			throw new InvalidOperationException("Стек пуст.");
		}

		return _items[Count - 1];
	}

	/// <summary>Проверяет наличие элемента в занятой части массива.</summary>
	public bool Contains(T item)
	{
		return Array.IndexOf(_items, item, 0, Count) >= 0;
	}

	/// <summary>Возвращает перечислитель от вершины к основанию.</summary>
	public IEnumerator<T> GetEnumerator()
	{
		return Enumerate(Count, _version).GetEnumerator();
	}

	/// <summary>Возвращает нетипизированный перечислитель.</summary>
	IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

	/// <summary>Вычисляет индекс массива по глубине от вершины.</summary>
	private int GetIndexAtDepth(int depth)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(depth);
		ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(depth, Count);
		return Count - 1 - depth;
	}

	/// <summary>Удваивает ёмкость массива до размещения нужного числа элементов.</summary>
	private void EnsureCapacity(int minimumCapacity)
	{
		if (minimumCapacity <= Capacity)
		{
			return;
		}

		if (minimumCapacity > Array.MaxLength)
		{
			throw new InvalidOperationException("Превышена допустимая ёмкость стека.");
		}

		int newCapacity = Math.Max(1, Capacity);
		while (newCapacity < minimumCapacity)
		{
			newCapacity = newCapacity <= Array.MaxLength / 2
				? newCapacity * 2
				: Array.MaxLength;
		}

		Array.Resize(ref _items, newCapacity);
	}

	/// <summary>Обходит элементы и отслеживает изменение стека.</summary>
	private IEnumerable<T> Enumerate(int count, int version)
	{
		for (var index = count - 1; index >= 0; index--)
		{
			ThrowIfModified(version);
			yield return _items[index];
		}

		ThrowIfModified(version);
	}

	/// <summary>Проверяет, что стек не менялся с начала обхода.</summary>
	private void ThrowIfModified(int version)
	{
		if (version != _version)
		{
			throw new InvalidOperationException("Стек изменён во время перечисления.");
		}
	}
}
