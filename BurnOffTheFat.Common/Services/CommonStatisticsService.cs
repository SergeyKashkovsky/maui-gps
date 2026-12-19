
using BurnOffTheFat.Common.Enums;
using BurnOffTheFat.Common.Models;
using BurnOffTheFat.Common.Models.Dto;

namespace BurnOffTheFat.Common.Services;

/// <summary>
/// Сервис для расчета и оторажения статистики тренировок
/// </summary>
public class CommonStatisticsService : WorkoutStatisticsModel
{
    /// <summary>
    /// Статистика тренировок каждого типа в периоде
    /// </summary>
    public IReadOnlyList<WorkoutStatisticsModel>? WorkoutTypes { get; } = [];
    /// <summary>
    /// Формирование общей статистики
    /// </summary>
    /// <param name="workouts"></param>
    /// <param name="speedMode">Предпочтительный тип тренировки для пользователя, который отображать в списке первым</param>
    /// <param name="now"></param>
    public CommonStatisticsService(IEnumerable<Track>? workouts, WorkoutType speedMode, DateTime? now = null)
        : base([], speedMode, now)
    {
        SpeedMode = speedMode;
        Workouts = workouts?.ToList();
        if ((Workouts?.Count ?? 0) == 0) return;

        var currentDate = now ?? DateTime.Now;

        WorkoutTypes = [.. Workouts!.GroupBy(x => x.SpeedMode)
            .Select(x => new WorkoutStatisticsModel(x, x.Key, currentDate))
            .Where(x=> x.Workouts?.Count > 0)
            .OrderByDescending(m => m.SpeedMode == speedMode)
            .ThenBy(m => m.SpeedMode)
            ];

        if ((WorkoutTypes?.Count ?? 0) == 0) return;

        WorkoutsLastWeek = WorkoutTypes!.Sum(x=> x.WorkoutsLastWeek);
        WorkoutsThatWeek = WorkoutTypes!.Sum(x => x.WorkoutsThatWeek);
        WorkoutsThatMonth = WorkoutTypes!.Sum(x => x.WorkoutsThatMonth);
        WorkoutsLastMonth = WorkoutTypes!.Sum(x => x.WorkoutsLastMonth);

        TimeThatWeek = TimeSpan.FromTicks(WorkoutTypes!.Sum(x => x.TimeThatWeek.Ticks));
        TimeLastWeek = TimeSpan.FromTicks(WorkoutTypes!.Sum(x => x.TimeLastWeek.Ticks));
        TimeThatMonth = TimeSpan.FromTicks(WorkoutTypes!.Sum(x => x.TimeThatMonth.Ticks));
        TimeLastMonth = TimeSpan.FromTicks(WorkoutTypes!.Sum(x => x.TimeLastMonth.Ticks));

        DistanceLastWeek = WorkoutTypes!.Sum(x => x.DistanceLastWeek);
        DistanceThatWeek = WorkoutTypes!.Sum(x => x.DistanceThatWeek);
        DistanceThatMonth = WorkoutTypes!.Sum(x => x.DistanceThatMonth);
        DistanceLastMonth = WorkoutTypes!.Sum(x => x.DistanceLastMonth);

        AverageSpeedKmhLastWeek = TimeLastWeek.TotalHours > 0 ? (DistanceLastWeek / 1000.0) / TimeLastWeek.TotalHours : 0;
        AverageSpeedKmhThatWeek = TimeThatWeek.TotalHours > 0 ? (DistanceThatWeek / 1000.0) / TimeThatWeek.TotalHours : 0;
        AverageSpeedKmhLastMonth = TimeLastMonth.TotalHours > 0 ? (DistanceLastMonth / 1000.0) / TimeLastMonth.TotalHours : 0;
        AverageSpeedKmhThatMonth = TimeThatMonth.TotalHours > 0 ? (DistanceThatMonth / 1000.0) / TimeThatMonth.TotalHours : 0;
    }
}
