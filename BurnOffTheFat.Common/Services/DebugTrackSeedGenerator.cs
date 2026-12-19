using BurnOffTheFat.Common.Enums;
using BurnOffTheFat.Common.Models.Dto;

namespace BurnOffTheFat.Common.Services;

/// <summary>
/// Генератор тестовых тренировок для режима отладки (DEBUG)
/// </summary>
public static class DebugTrackSeedGenerator
{
    /// <summary>
    /// Формирует набор тестовых тренировок для всех типов активности:
    /// - 1 тренировка каждого типа на текущей неделе (в текущий день, чтобы гарантированно попасть и в текущий месяц)
    /// - 3 тренировки каждого типа на прошлой неделе
    /// - 3 тренировки каждого типа в прошлом месяце
    /// </summary>
    /// <param name="userId">Идентификатор пользователя</param>
    /// <param name="now">Опорная дата (по умолчанию <see cref="DateTime.Now"/>)</param>
    /// <returns>Список сгенерированных треков, отсортированный по убыванию даты</returns>
    public static List<Track> Generate(Guid userId, DateTime? now = null)
    {
        var currentDate = now ?? DateTime.Now;
        var result = new List<Track>();

        int daysSinceMonday = ((int)currentDate.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
        var startOfCurrentWeek = currentDate.Date.AddDays(-daysSinceMonday);
        var startOfLastWeek = startOfCurrentWeek.AddDays(-7);

        var startOfCurrentMonth = new DateTime(currentDate.Year, currentDate.Month, 1);
        var startOfLastMonth = startOfCurrentMonth.AddMonths(-1);

        var allModes = Enum.GetValues<WorkoutType>();

        foreach (var mode in allModes)
        {
            // 1. Текущая неделя (и текущий месяц): 1 тренировка в текущий день
            var thisWeekDate = currentDate.Date.AddHours(9);
            if (thisWeekDate >= currentDate)
            {
                thisWeekDate = currentDate.AddHours(-2);
            }
            result.Add(CreateTrack(userId, mode, thisWeekDate, durationMinutes: 45));

            // 2. Прошлая неделя: 3 тренировки (Пн, Ср, Сб)
            var lastWeekOffsets = new[] { 0, 2, 5 };
            for (int i = 0; i < lastWeekOffsets.Length; i++)
            {
                var date = startOfLastWeek.AddDays(lastWeekOffsets[i]).AddHours(10 + i);
                result.Add(CreateTrack(userId, mode, date, durationMinutes: 35 + i * 10));
            }

            // 3. Прошлый месяц: 3 тренировки (5-е, 12-е и 19-е числа прошлого месяца),
            // чтобы гарантированно не пересекаться с прошлой неделей
            var lastMonthDays = new[] { 4, 11, 18 };
            for (int i = 0; i < lastMonthDays.Length; i++)
            {
                var date = startOfLastMonth.AddDays(lastMonthDays[i]).AddHours(11 + i);
                result.Add(CreateTrack(userId, mode, date, durationMinutes: 40 + i * 15));
            }
        }

        return result.OrderByDescending(t => t.StartTime).ToList();
    }

    /// <summary>
    /// Создание трека
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="mode"></param>
    /// <param name="startTime"></param>
    /// <param name="durationMinutes"></param>
    /// <returns></returns>
    private static Track CreateTrack(Guid userId, WorkoutType mode, DateTime startTime, int durationMinutes)
    {
        // Подбираем реалистичную среднюю скорость (км/ч) под каждый режим
        var baseSpeedKmh = mode switch
        {
            WorkoutType.Walking => 5.4,
            WorkoutType.Running => 10.5,
            WorkoutType.Cycling => 22.0,
            WorkoutType.Motorized => 55.0,
            _ => 6.0
        };

        var varianceFactor = 0.85 + Random.Shared.NextDouble() * 0.30;
        var speedKmh = baseSpeedKmh * varianceFactor;

        // Случайное отклонение длительности от -10 до +10 минут (с точностью до секунд)
        var durationOffsetSeconds = Random.Shared.Next(-600, 601);
        var totalSeconds = Math.Max(15 * 60, durationMinutes * 60 + durationOffsetSeconds);
        var duration = TimeSpan.FromSeconds(totalSeconds);

        var distanceMeters = speedKmh * 1000.0 * duration.TotalHours;


        return new Track
        {
            Title = $"Тренировка {startTime:dd.MM.yyyy HH:mm}",
            UserId = userId,
            SpeedMode = mode,
            StartTime = startTime,
            EndTime = startTime.Add(duration),
            Duration = duration,
            TotalDistanceMeters = Math.Round(distanceMeters, 1)
        };
    }
}
