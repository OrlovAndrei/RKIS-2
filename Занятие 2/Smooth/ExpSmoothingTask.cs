using System.Collections.Generic;

namespace yield;

public static class ExpSmoothingTask
{
	public static IEnumerable<DataPoint> SmoothExponentialy(this IEnumerable<DataPoint> data, double alpha)
	{
		double? previousSmoothed = null;

		foreach (var point in data)
		{
			double smoothed;
			if (previousSmoothed == null)
				smoothed = point.OriginalY;
			else
				smoothed = alpha * point.OriginalY + (1 - alpha) * previousSmoothed.Value;

			previousSmoothed = smoothed;
			yield return new DataPoint(point.X, point.OriginalY, smoothed);
		}
	}
}
