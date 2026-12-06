using BurnOffTheFat.Common.Enums;
using BurnOffTheFat.Common.Models.Dto;
using BurnOffTheFat.Common.Utils;

namespace BurnOffTheFat.Common.Models;

/// <summary>
/// Модель статистики для типа тренировки
/// </summary>
public class WorkoutStatisticsModel
{
    /// <summary>
    /// Режим тренировки
    /// </summary>
    public SpeedMode SpeedMode { get; init; }
    /// <summary>
    /// Тренировки указанного типа
    /// </summary>
    public List<Track>? Workouts { get; init; }

    #region количество тренировок
    public int WorkoutsThatWeek { get; init; }
    public int WorkoutsLastWeek { get; init; }
    public int WorkoutsThatMonth { get; init; }
    public int WorkoutsLastMonth { get; init; }
    #endregion
    #region время тренировок
    public TimeSpan TimeThatWeek { get; init; }
    public TimeSpan TimeLastWeek { get; init; }
    public TimeSpan TimeThatMonth { get; init; }
    public TimeSpan TimeLastMonth { get; init; }
    #endregion
    #region расстояние, м
    public double DistanceThatWeek { get; init; }
    public double DistanceLastWeek { get; init; }
    public double DistanceThatMonth { get; init; }
    public double DistanceLastMonth { get; init; }
    #endregion
    #region скорость, км/ч
    public double AverageSpeedKmhLastWeek { get; init; }
    public double AverageSpeedKmhThatWeek { get; init; }
    public double AverageSpeedKmhLastMonth { get; init; }
    public double AverageSpeedKmhThatMonth { get; init; }
    #endregion

    #region темп мин/км
    public string AveragePaceLastWeek => PaceFormatter.Format(AverageSpeedKmhLastWeek);
    public string AveragePaceThatWeek => PaceFormatter.Format(AverageSpeedKmhThatWeek);
    public string AveragePaceLastMonth => PaceFormatter.Format(AverageSpeedKmhLastMonth);
    public string AveragePaceThatMonth => PaceFormatter.Format(AverageSpeedKmhThatMonth);
    #endregion

    /// <summary>
    /// Количество тренировок за эту неделю и сравнение с количеством за прошлую
    /// </summary>
    public string WeekWorkoutsText => $"Тренировки: {WorkoutsThatWeek} ({WorkoutsThatWeek - WorkoutsLastWeek:+0;-0;0})";
    /// <summary>
    /// Количество тренировок за этот месяц и сравнение с количеством за прошлый
    /// </summary>
    public string MonthWorkoutsText => $"Тренировки: {WorkoutsThatMonth} ({WorkoutsThatMonth - WorkoutsLastMonth:+0;-0;0})";

    /// <summary>
    /// Продолжительность тренировок за эту неделю и сравнение с продолжительностью за прошлую
    /// </summary>
    public string WeekTimeText => $"Время: {(int)TimeThatWeek.TotalHours:D2}:{TimeThatWeek.ToString("mm:ss")} ({(int)(TimeThatWeek - TimeLastWeek).TotalMinutes:+0;-0;0} мин.)";
    /// <summary>
    /// Продолжительность тренировок за этот месяц и сравнение с продолжительностью за прошлый
    /// </summary>
    public string MonthTimeText => $"Время: {(int)TimeThatMonth.TotalHours:D2}:{TimeThatMonth.ToString("mm:ss")} ({(int)(TimeThatMonth - TimeLastMonth).TotalMinutes:+0;-0;0} мин.)";

    /// <summary>
    /// Пройденный путь за эту неделю и сравнение за прошлую неделю
    /// </summary>
    public string WeekDistanceText => $"Расстояние: {DistanceThatWeek / 1000.0:F2} км ({(DistanceThatWeek - DistanceLastWeek) / 1000.0:+0.000;-0.000;0.000} км.)";
    /// <summary>
    /// Пройденный путь тренировок за этот месяц и сравнение за прошлый
    /// </summary>
    public string MonthDistanceText => $"Расстояние: {DistanceThatMonth/1000.0:F2} км ({(DistanceThatMonth - DistanceLastMonth)/1000.0:+0.000;-0.000;0.000} км.)";

    /// <summary>
    /// Средняя скорость за эту неделю и сравнение со скоростью за прошлую
    /// </summary>
    public string WeekSpeedText => $"Скорость: {AverageSpeedKmhThatWeek:F2} км/ч ({AverageSpeedKmhThatWeek - AverageSpeedKmhLastWeek:+0.00;-0.00;0.00} км/ч)";

    /// <summary>
    /// Средняя скорость за этот месяц и сравнение со скоростью за прошлый
    /// </summary>
    public string MonthSpeedText => $"Скорость: {AverageSpeedKmhThatMonth:F2} км/ч ({AverageSpeedKmhThatMonth - AverageSpeedKmhLastMonth:+0.00;-0.00;0.00} км/ч)";

    /// <summary>
    /// Средний темп за эту неделю и сравнение с темпом за прошлую
    /// </summary>
    public string WeekPaceText => $"Темп: {AveragePaceThatWeek} (прошл.: {AveragePaceLastWeek})";

    /// <summary>
    /// Средний темп за этот месяц и сравнение с темпом за прошлый
    /// </summary>
    public string MonthPaceText => $"Темп: {AveragePaceThatMonth} (прошл.: {AveragePaceLastMonth})";

    public WorkoutStatisticsModel(IEnumerable<Track>? workouts, SpeedMode speedMode, DateTime? now = null)
    {
        SpeedMode = speedMode;
        Workouts = workouts?.Where(x => x.SpeedMode == SpeedMode)?.ToList();
        if ((Workouts?.Count ?? 0) == 0) return;

        var currentDate = now ?? DateTime.Now;
        var startOfCurrentMonth = new DateTime(currentDate.Year, currentDate.Month, 1);
        var startOfLastMonth = startOfCurrentMonth.AddMonths(-1);
        var endOfLastMonth = startOfCurrentMonth.AddSeconds(-1);

        int daysSinceMonday = ((int)currentDate.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
        var startOfCurrentWeek = currentDate.Date.AddDays(-daysSinceMonday);
        var startOfLastWeek = startOfCurrentWeek.AddDays(-7);
        var endOfLastWeek = startOfCurrentWeek.AddSeconds(-1);

        var lastMonth = Workouts!.Where(x => x.StartTime >= startOfLastMonth && x.StartTime <= endOfLastMonth).ToList();
        var currentMonth = Workouts!.Where(x => x.StartTime >= startOfCurrentMonth).ToList();
        var lastWeek = Workouts!.Where(x => x.StartTime >= startOfLastWeek && x.StartTime <= endOfLastWeek).ToList();
        var currentWeek = Workouts!.Where(x => x.StartTime >= startOfCurrentWeek).ToList();

        WorkoutsLastWeek = lastWeek?.Count ?? 0;
        WorkoutsThatWeek = currentWeek?.Count ?? 0;
        WorkoutsThatMonth = currentMonth?.Count ?? 0;
        WorkoutsLastMonth = lastMonth?.Count ?? 0;

        TimeThatWeek = TimeSpan.FromTicks(currentWeek?.Sum(x => x.Duration.Ticks) ?? 0);
        TimeLastWeek = TimeSpan.FromTicks(lastWeek?.Sum(x => x.Duration.Ticks) ?? 0);
        TimeThatMonth = TimeSpan.FromTicks(currentMonth?.Sum(x => x.Duration.Ticks) ?? 0);
        TimeLastMonth = TimeSpan.FromTicks(lastMonth?.Sum(x => x.Duration.Ticks) ?? 0);

        DistanceLastWeek = lastWeek?.Sum(x => x.TotalDistanceMeters) ?? 0;
        DistanceThatWeek = currentWeek?.Sum(x => x.TotalDistanceMeters) ?? 0;
        DistanceThatMonth = currentMonth?.Sum(x => x.TotalDistanceMeters) ?? 0;
        DistanceLastMonth = lastMonth?.Sum(x => x.TotalDistanceMeters) ?? 0;

        AverageSpeedKmhLastWeek = TimeLastWeek.TotalHours > 0 ? (DistanceLastWeek / 1000.0) / TimeLastWeek.TotalHours : 0;
        AverageSpeedKmhThatWeek = TimeThatWeek.TotalHours > 0 ? (DistanceThatWeek / 1000.0) / TimeThatWeek.TotalHours : 0;
        AverageSpeedKmhLastMonth = TimeLastMonth.TotalHours > 0 ? (DistanceLastMonth / 1000.0) / TimeLastMonth.TotalHours : 0;
        AverageSpeedKmhThatMonth = TimeThatMonth.TotalHours > 0 ? (DistanceThatMonth / 1000.0) / TimeThatMonth.TotalHours : 0;

    }
}
