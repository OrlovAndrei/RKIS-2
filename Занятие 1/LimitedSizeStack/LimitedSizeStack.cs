using System;
using System.Collections.Generic;

namespace LimitedSizeStack;

public class LimitedSizeStack<T>
{
	private readonly LinkedList<T> items;
	private readonly int undoLimit;

	public LimitedSizeStack(int undoLimit)
	{
		this.undoLimit = undoLimit;
		items = new LinkedList<T>();
	}

	public void Push(T item)
	{
		if (undoLimit <= 0) return;

		items.AddLast(item);
		if (items.Count > undoLimit)
			items.RemoveFirst();
	}

	public T Pop()
	{
		if (items.Count == 0)
			throw new InvalidOperationException("Список пустой");

		var last = items.Last.Value;
		items.RemoveLast();
		return last;
	}

	public int Count => items.Count;
}
