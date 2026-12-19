using BurnOffTheFat.Common.Enums;
using BurnOffTheFat.Common.Models;
using BurnOffTheFat.Common.Models.Dto;

namespace BurnOffTreFat.Common.Tests;

/// <summary>
/// Методы тестирования модели статистики тренировок определенного типа
/// </summary>
[TestFixture]
[SetCulture("ru-RU")]
public class WorkoutStatisticsModelTests
{
    /// <summary>
    /// Проверка правильности формирования текстов для отображения тренировок 
    /// </summary>
    [Test]
    public void ShouldCalculateStatisticsAndFormatOutputCorrectly()
    {
        // Точка отсчёта: Среда, 14 октября 2026, 15:00
        // Текущая неделя: Пн 12 окт — Вс 18 окт
        // Прошлая неделя: Пн 5 окт — Вс 11 окт
        // Текущий месяц: Октябрь 2026
        // Прошлый месяц: Сентябрь 2026
        var referenceDate = new DateTime(2026, 10, 14, 15, 0, 0);

        var tracks = new List<Track>
    {
        // --- Текущая неделя (и текущий месяц) ---
        new()
        {
            SpeedMode = WorkoutType.Running,
            StartTime = new DateTime(2026, 10, 13, 10, 0, 0), // Вт 13 окт
            Duration = TimeSpan.FromMinutes(60),              // 1 час
            TotalDistanceMeters = 12000                       // 12 км (12 км/ч, темп 5' 00'')
        },

        // --- Прошлая неделя (но всё ещё текущий месяц) ---
        new()
        {
            SpeedMode = WorkoutType.Running,
            StartTime = new DateTime(2026, 10, 8, 10, 0, 0),  // Чт 8 окт
            Duration = TimeSpan.FromMinutes(30),              // 30 мин
            TotalDistanceMeters = 5000                        // 5 км (10 км/ч, темп 6' 00'')
        },
        new ()
        {
            SpeedMode = WorkoutType.Running,
            StartTime = new DateTime(2026, 10, 10, 10, 0, 0), // Сб 10 окт
            Duration = TimeSpan.FromMinutes(30),              // 30 мин
            TotalDistanceMeters = 5000                        // 5 км (10 км/ч)
        },
        // Итого за прошлую неделю: 2 тренировки, 1 час (60 мин), 10 км, 10 км/ч, темп 6' 00''
        // Итого за текущий месяц (октябрь): 3 тренировки, 2 часа (120 мин), 22 км, 11 км/ч, темп 5' 27''

        // --- Прошлый месяц (Сентябрь 2026) ---
        new ()
        {
            SpeedMode = WorkoutType.Running,
            StartTime = new DateTime(2026, 9, 20, 10, 0, 0),
            Duration = TimeSpan.FromMinutes(90),              // 1.5 часа
            TotalDistanceMeters = 15000                       // 15 км (10 км/ч, темп 6' 00'')
        },

        // --- Тренировка другого типа (должна быть проигнорирована) ---
        new ()
        {
            SpeedMode = WorkoutType.Walking,
            StartTime = new DateTime(2026, 10, 13, 12, 0, 0),
            Duration = TimeSpan.FromMinutes(100),
            TotalDistanceMeters = 50000
        }
    };

        // Act
        var stats = new WorkoutStatisticsModel(tracks, WorkoutType.Running, referenceDate);

        // Assert: проверка недельной статистики
        Assert.Multiple(() =>
        {
            Assert.That(stats.WeekWorkoutsText, Is.EqualTo("Количество: 1 | 2 (-1)"));
            Assert.That(stats.WeekTimeText, Is.EqualTo("Время: 01:00:00 | 01:00:00 (0 мин.)"));
            Assert.That(stats.WeekDistanceText, Is.EqualTo("Расстояние: 12,0 км | 10,0 км (+2,0 км.)"));
            Assert.That(stats.WeekSpeedText, Is.EqualTo("Ср. скорость: 12,0 км/ч | 10,0 км/ч (+2,00 км/ч)"));
            Assert.That(stats.WeekPaceText, Is.EqualTo("Ср. темп: 5' 00'' | 6' 00''"));
        });

        // Assert: проверка месячной статистики
        Assert.Multiple(() =>
        {
            Assert.That(stats.MonthWorkoutsText, Is.EqualTo("Количество: 3 | 1 (+2)"));
            Assert.That(stats.MonthTimeText, Is.EqualTo("Время: 02:00:00 | 01:30:00 (+30 мин.)"));
            Assert.That(stats.MonthDistanceText, Is.EqualTo("Расстояние: 22,0 км | 15,0 км (+7,0 км.)"));
            Assert.That(stats.MonthSpeedText, Is.EqualTo("Ср. скорость: 11,0 км/ч | 10,0 км/ч (+1,00 км/ч)"));
            Assert.That(stats.MonthPaceText, Is.EqualTo("Ср. темп: 5' 27'' | 6' 00''"));
        });
    }
    /// <summary>
    /// Проверка правильности формирования текстов для отображения в случае отсутствия данных
    /// </summary>
    [Test]
    public void ShouldHandleEmptyWorkoutsGracefully()
    {
        var stats = new WorkoutStatisticsModel([], WorkoutType.Running);

        Assert.Multiple(() =>
        {
            Assert.That(stats.WeekWorkoutsText, Is.EqualTo("Количество: 0 | 0 (0)"));
            Assert.That(stats.WeekTimeText, Is.EqualTo("Время: 00:00:00 | 00:00:00 (0 мин.)"));
            Assert.That(stats.WeekDistanceText, Is.EqualTo("Расстояние: 0,0 км | 0,0 км (0,0 км.)"));
            Assert.That(stats.WeekSpeedText, Is.EqualTo("Ср. скорость: 0,0 км/ч | 0,0 км/ч (0,00 км/ч)"));
            Assert.That(stats.WeekPaceText, Is.EqualTo("Ср. темп: - | -"));
        });
    }

    /// <summary>
    /// Проверка правильности формирования текстов для отображения в случае отсутствия данных
    /// </summary>
    [Test]
    public void ShouldHandleNullWorkoutsGracefully()
    {
        var stats = new WorkoutStatisticsModel(null, WorkoutType.Running);

        Assert.Multiple(() =>
        {
            Assert.That(stats.WeekWorkoutsText, Is.EqualTo("Количество: 0 | 0 (0)"));
            Assert.That(stats.WeekTimeText, Is.EqualTo("Время: 00:00:00 | 00:00:00 (0 мин.)"));
            Assert.That(stats.WeekDistanceText, Is.EqualTo("Расстояние: 0,0 км | 0,0 км (0,0 км.)"));
            Assert.That(stats.WeekSpeedText, Is.EqualTo("Ср. скорость: 0,0 км/ч | 0,0 км/ч (0,00 км/ч)"));
            Assert.That(stats.WeekPaceText, Is.EqualTo("Ср. темп: - | -"));
        });
    }
}
