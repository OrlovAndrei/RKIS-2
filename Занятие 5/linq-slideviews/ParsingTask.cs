using System;
using System.Collections.Generic;
using System.Linq;

namespace linq_slideviews;

public class ParsingTask
{
	/// <param name="lines">все строки файла, которые нужно распарсить. Первая строка заголовочная.</param>
	/// <returns>Словарь: ключ — идентификатор слайда, значение — информация о слайде</returns>
	/// <remarks>Метод должен пропускать некорректные строки, игнорируя их</remarks>
	public static IDictionary<int, SlideRecord> ParseSlideRecords(IEnumerable<string> lines)
	{
		return lines
			.Skip(1)
			.Select(line => line.Split(';'))
			.Where(parts => parts.Length == 3 &&
						   int.TryParse(parts[0], out _) &&
						   Enum.TryParse<SlideType>(parts[2], true, out _))
			.Select(parts => new SlideRecord(
				int.Parse(parts[0]),
				Enum.Parse<SlideType>(parts[2], true),
				parts[1]))
			.ToDictionary(slide => slide.SlideId);
	}

	/// <param name="lines">все строки файла, которые нужно распарсить. Первая строка — заголовочная.</param>
	/// <param name="slides">Словарь информации о слайдах по идентификатору слайда.
	/// Такой словарь можно получить методом ParseSlideRecords</param>
	/// <returns>Список информации о посещениях</returns>
	/// <exception cref="FormatException">Если среди строк есть некорректные</exception>
	public static IEnumerable<VisitRecord> ParseVisitRecords(
		IEnumerable<string> lines, IDictionary<int, SlideRecord> slides)
	{
		return lines
			.Skip(1)
			.Select(line => line.Split(';'))
			.Select(parts =>
			{
				if (parts.Length != 4 ||
					!int.TryParse(parts[0], out int userId) ||
					!int.TryParse(parts[1], out int slideId) ||
					!DateTime.TryParse($"{parts[3]} {parts[2]}", out DateTime dateTime) ||
					!slides.ContainsKey(slideId))
					throw new FormatException($"Неправильная строка [{string.Join(";", parts)}]");

				return new VisitRecord(
					userId,
					slideId,
					dateTime,
					slides[slideId].SlideType);
			});
	}
}
