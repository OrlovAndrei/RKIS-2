using System;
using System.Collections.Generic;
using System.Linq;

namespace yield;

public static class MovingMaxTask
{
	public static IEnumerable<DataPoint> MovingMax(this IEnumerable<DataPoint> data, int windowWidth)
	{
		var window = new Queue<double>();
		var maxDeque = new LinkedList<double>();

		foreach (var point in data)
		{
			window.Enqueue(point.OriginalY);

			while (maxDeque.Count > 0 && maxDeque.Last.Value < point.OriginalY)
				maxDeque.RemoveLast();
			maxDeque.AddLast(point.OriginalY);

			if (window.Count > windowWidth)
			{
				var oldValue = window.Dequeue();
				if (maxDeque.First.Value == oldValue)
					maxDeque.RemoveFirst();
			}

			yield return new DataPoint(point.X, point.OriginalY, maxDeque.First.Value);
		}
	}
}
