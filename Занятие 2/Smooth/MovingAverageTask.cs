using System.Collections.Generic;
using System.Linq;

namespace yield;

public static class MovingAverageTask
{
	public static IEnumerable<DataPoint> MovingAverage(this IEnumerable<DataPoint> data, int windowWidth)
	{
		var queue = new Queue<double>();
		double sum = 0;

		foreach (var point in data)
		{
			queue.Enqueue(point.OriginalY);
			sum += point.OriginalY;

			if (queue.Count > windowWidth)
			{
				sum -= queue.Dequeue();
			}

			double average = sum / queue.Count;
			yield return new DataPoint(point.X, point.OriginalY, average);
		}
	}
}
