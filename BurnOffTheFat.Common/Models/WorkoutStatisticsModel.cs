using BurnOffTheFat.Common.Enums;
using BurnOffTheFat.Common.Models.Dto;
using BurnOffTheFat.Common.Utils;

namespace BurnOffTheFat.Common.Models;
/// <summary>
/// Модель статистики тренировок для заданного типа активности за текущую/прошлую неделю и текущий/прошлый месяц
/// </summary>
public class WorkoutStatisticsModel
{
    /// <summary>
    /// Режим (тип) тренировки, по которому фильтруется статистика
    /// </summary>
    public WorkoutType SpeedMode { get; init; }

    /// <summary>
    /// Список тренировок, относящихся к выбранному режиму <see cref="SpeedMode"/>
    /// </summary>
    public List<Track>? Workouts { get; init; }

    #region Количество тренировок

    /// <summary>
    /// Количество тренировок за текущую неделю (с понедельника)
    /// </summary>
    public int WorkoutsThatWeek { get; init; }

    /// <summary>
    /// Количество тренировок за прошлую неделю
    /// </summary>
    public int WorkoutsLastWeek { get; init; }

    /// <summary>
    /// Количество тренировок за текущий месяц
    /// </summary>
    public int WorkoutsThatMonth { get; init; }

    /// <summary>
    /// Количество тренировок за прошлый месяц
    /// </summary>
    public int WorkoutsLastMonth { get; init; }

    #endregion

    #region Продолжительность тренировок

    /// <summary>
    /// Суммарная продолжительность тренировок за текущую неделю
    /// </summary>
    public TimeSpan TimeThatWeek { get; init; }

    /// <summary>
    /// Суммарная продолжительность тренировок за прошлую неделю
    /// </summary>
    public TimeSpan TimeLastWeek { get; init; }

    /// <summary>
    /// Суммарная продолжительность тренировок за текущий месяц
    /// </summary>
    public TimeSpan TimeThatMonth { get; init; }

    /// <summary>
    /// Суммарная продолжительность тренировок за прошлый месяц
    /// </summary>
    public TimeSpan TimeLastMonth { get; init; }

    #endregion

    #region Расстояние, м

    /// <summary>
    /// Суммарное расстояние за текущую неделю в метрах
    /// </summary>
    public double DistanceThatWeek { get; init; }

    /// <summary>
    /// Суммарное расстояние за прошлую неделю в метрах
    /// </summary>
    public double DistanceLastWeek { get; init; }

    /// <summary>
    /// Суммарное расстояние за текущий месяц в метрах
    /// </summary>
    public double DistanceThatMonth { get; init; }

    /// <summary>
    /// Суммарное расстояние за прошлый месяц в метрах
    /// </summary>
    public double DistanceLastMonth { get; init; }

    #endregion

    #region Средняя скорость, км/ч

    /// <summary>
    /// Средняя скорость за прошлую неделю в км/ч
    /// </summary>
    public double AverageSpeedKmhLastWeek { get; init; }

    /// <summary>
    /// Средняя скорость за текущую неделю в км/ч
    /// </summary>
    public double AverageSpeedKmhThatWeek { get; init; }

    /// <summary>
    /// Средняя скорость за прошлый месяц в км/ч
    /// </summary>
    public double AverageSpeedKmhLastMonth { get; init; }

    /// <summary>
    /// Средняя скорость за текущий месяц в км/ч
    /// </summary>
    public double AverageSpeedKmhThatMonth { get; init; }

    #endregion

    #region Средний темп, мин/км

    /// <summary>
    /// Отформатированный средний темп за прошлую неделю
    /// </summary>
    public string AveragePaceLastWeek => PaceFormatter.Format(AverageSpeedKmhLastWeek);

    /// <summary>
    /// Отформатированный средний темп за текущую неделю
    /// </summary>
    public string AveragePaceThatWeek => PaceFormatter.Format(AverageSpeedKmhThatWeek);

    /// <summary>
    /// Отформатированный средний темп за прошлый месяц
    /// </summary>
    public string AveragePaceLastMonth => PaceFormatter.Format(AverageSpeedKmhLastMonth);

    /// <summary>
    /// Отформатированный средний темп за текущий месяц
    /// </summary>
    public string AveragePaceThatMonth => PaceFormatter.Format(AverageSpeedKmhThatMonth);

    #endregion

    #region Текстовые представления для UI

    /// <summary>
    /// Строка с количеством тренировок за текущую неделю и разницей относительно прошлой недели
    /// </summary>
    public string WeekWorkoutsText =>
        $"Количество: {WorkoutsThatWeek} | {WorkoutsLastWeek} ({WorkoutsThatWeek - WorkoutsLastWeek:+0;-0;0})";

    /// <summary>
    /// Строка с количеством тренировок за текущий месяц и разницей относительно прошлого месяца
    /// </summary>
    public string MonthWorkoutsText =>
        $"Количество: {WorkoutsThatMonth} | {WorkoutsLastMonth} ({WorkoutsThatMonth - WorkoutsLastMonth:+0;-0;0})";

    /// <summary>
    /// Строка с суммарной продолжительностью тренировок за текущую неделю и разницей в минутах относительно прошлой недели
    /// </summary>
    public string WeekTimeText =>
        $"Время: {(int)TimeThatWeek.TotalHours:D2}:{TimeThatWeek:mm\\:ss} | {(int)TimeLastWeek.TotalHours:D2}:{TimeLastWeek:mm\\:ss} ({(int)Math.Round((TimeThatWeek - TimeLastWeek).TotalMinutes):+0;-0;0} мин.)";

    /// <summary>
    /// Строка с суммарной продолжительностью тренировок за текущий месяц и разницей в минутах относительно прошлого месяца
    /// </summary>
    public string MonthTimeText =>
        $"Время: {(int)TimeThatMonth.TotalHours:D2}:{TimeThatMonth:mm\\:ss} | {(int)TimeLastMonth.TotalHours:D2}:{TimeLastMonth:mm\\:ss} ({(int)Math.Round((TimeThatMonth - TimeLastMonth).TotalMinutes):+0;-0;0} мин.)";

    /// <summary>
    /// Строка с пройденным расстоянием за текущую неделю в километрах и разницей относительно прошлой недели
    /// </summary>
    public string WeekDistanceText =>
        $"Расстояние: {DistanceThatWeek / 1000.0:F1} км | {DistanceLastWeek / 1000.0:F1} км ({(DistanceThatWeek - DistanceLastWeek) / 1000.0:+0.0;-0.0;0.0} км.)";

    /// <summary>
    /// Строка с пройденным расстоянием за текущий месяц в километрах и разницей относительно прошлого месяца
    /// </summary>
    public string MonthDistanceText =>
        $"Расстояние: {DistanceThatMonth / 1000.0:F1} км | {DistanceLastMonth / 1000.0:F1} км ({(DistanceThatMonth - DistanceLastMonth) / 1000.0:+0.0;-0.0;0.0} км.)";

    /// <summary>
    /// Строка со средней скоростью за текущую неделю и разницей относительно прошлой недели
    /// </summary>
    public string WeekSpeedText =>
        $"Ср. скорость: {AverageSpeedKmhThatWeek:F1} км/ч | {AverageSpeedKmhLastWeek:F1} км/ч ({AverageSpeedKmhThatWeek - AverageSpeedKmhLastWeek:+0.00;-0.00;0.00} км/ч)";

    /// <summary>
    /// Строка со средней скоростью за текущий месяц и разницей относительно прошлого месяца
    /// </summary>
    public string MonthSpeedText =>
        $"Ср. скорость: {AverageSpeedKmhThatMonth:F1} км/ч | {AverageSpeedKmhLastMonth:F1} км/ч ({AverageSpeedKmhThatMonth - AverageSpeedKmhLastMonth:+0.00;-0.00;0.00} км/ч)";

    /// <summary>
    /// Строка со средним темпом за текущую неделю и значением за прошлую неделю
    /// </summary>
    public string WeekPaceText =>
        $"Ср. темп: {AveragePaceThatWeek} | {AveragePaceLastWeek}"; 

    /// <summary>
    /// Строка со средним темпом за текущий месяц и значением за прошлый месяц
    /// </summary>
    public string MonthPaceText =>
        $"Ср. темп: {AveragePaceThatMonth} | {AveragePaceLastMonth}";

    #endregion

    /// <summary>
    /// Инициализирует новый экземпляр модели и рассчитывает статистику тренировок по периодам
    /// </summary>
    /// <param name="workouts">Исходная коллекция всех тренировок</param>
    /// <param name="speedMode">Режим тренировки для фильтрации</param>
    /// <param name="now">Опорная дата и время для расчёта границ периодов (если не задано, используется <see cref="DateTime.Now"/>)</param>
    public WorkoutStatisticsModel(IEnumerable<Track>? workouts, WorkoutType speedMode, DateTime? now = null)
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

        var lastMonth = Workouts!.Where(x =>
        {
            var localStart = x.StartTime.ToLocalTime();
            return localStart >= startOfLastMonth && localStart < startOfCurrentMonth;
        }).ToList();

        var currentMonth = Workouts!.Where(x => x.StartTime.ToLocalTime() >= startOfCurrentMonth).ToList();

        var lastWeek = Workouts!.Where(x =>
        {
            var localStart = x.StartTime.ToLocalTime();
            return localStart >= startOfLastWeek && localStart < startOfCurrentWeek;
        }).ToList();

        var currentWeek = Workouts!.Where(x => x.StartTime.ToLocalTime() >= startOfCurrentWeek).ToList();

        WorkoutsLastWeek = lastWeek.Count;
        WorkoutsThatWeek = currentWeek.Count;
        WorkoutsThatMonth = currentMonth.Count;
        WorkoutsLastMonth = lastMonth.Count;

        TimeThatWeek = TimeSpan.FromTicks(currentWeek.Sum(x => x.Duration.Ticks));
        TimeLastWeek = TimeSpan.FromTicks(lastWeek.Sum(x => x.Duration.Ticks));
        TimeThatMonth = TimeSpan.FromTicks(currentMonth.Sum(x => x.Duration.Ticks));
        TimeLastMonth = TimeSpan.FromTicks(lastMonth.Sum(x => x.Duration.Ticks));

        DistanceLastWeek = lastWeek.Sum(x => x.TotalDistanceMeters);
        DistanceThatWeek = currentWeek.Sum(x => x.TotalDistanceMeters);
        DistanceThatMonth = currentMonth.Sum(x => x.TotalDistanceMeters);
        DistanceLastMonth = lastMonth.Sum(x => x.TotalDistanceMeters);

        AverageSpeedKmhLastWeek = TimeLastWeek.TotalHours > 0 ? (DistanceLastWeek / 1000.0) / TimeLastWeek.TotalHours : 0;
        AverageSpeedKmhThatWeek = TimeThatWeek.TotalHours > 0 ? (DistanceThatWeek / 1000.0) / TimeThatWeek.TotalHours : 0;
        AverageSpeedKmhLastMonth = TimeLastMonth.TotalHours > 0 ? (DistanceLastMonth / 1000.0) / TimeLastMonth.TotalHours : 0;
        AverageSpeedKmhThatMonth = TimeThatMonth.TotalHours > 0 ? (DistanceThatMonth / 1000.0) / TimeThatMonth.TotalHours : 0;
    }
}
