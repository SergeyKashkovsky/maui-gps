using BurnOffTheFat.Common.Enums;
using BurnOffTheFat.Common.Models;
using BurnOffTheFat.Common.Services;
using BurnOffTheFat.Common.Utils;

namespace GpsTrackerPrototype.Models;

/// <summary>
/// Карточка статистики по одному виду активности для выбранного периода (неделя или месяц)
/// </summary>
public sealed class PeriodStatisticCardModel
{
    /// <summary>
    /// Тип тренировки
    /// </summary>
    public WorkoutType SpeedMode { get; init; }
    /// <summary>
    /// Количество тренировок
    /// </summary>
    public string WorkoutsText { get; init; } = string.Empty;
    /// <summary>
    /// Продожительность тренировок
    /// </summary>
    public string TimeText { get; init; } = string.Empty;
    /// <summary>
    /// Общий пройденный путь
    /// </summary>
    public string DistanceText { get; init; } = string.Empty;

    /// <summary>
    /// Строка темпа (для Running) или средней скорости (для Walking, Cycling, Motorized)
    /// </summary>
    public string SpeedOrPaceText { get; init; } = string.Empty;
    /// <summary>
    /// Короткий текст статистики тренировок определенного типа в указанном диапазоне
    /// </summary>
    public string ShortStatisticsText { get; init;  } = string.Empty;
    /// <summary>
    /// Короткий текст, описывающий разницу параметра времени тренировок с предыдущим периодом 
    /// </summary>
    public string LastPeriodComparisonText { get; init; } = string.Empty;
    /// <summary>
    /// Создание данных для представления из модели тренировок определенного типа
    /// </summary>
    /// <param name="model"></param>
    /// <param name="isMonthPeriod"></param>
    /// <returns></returns>
    public static PeriodStatisticCardModel FromModel(WorkoutStatisticsModel model, bool isMonthPeriod)
    {
        // TODO: костыль для краткости, должен быть Switch для типов тренировок
        var showPace = model is not CommonStatisticsService && model.SpeedMode == WorkoutType.Running;

        return new PeriodStatisticCardModel
        {
            SpeedMode = model.SpeedMode,
            WorkoutsText = isMonthPeriod ? model.MonthWorkoutsText : model.WeekWorkoutsText,
            TimeText = isMonthPeriod ? model.MonthTimeText : model.WeekTimeText,
            DistanceText = isMonthPeriod ? model.MonthDistanceText : model.WeekDistanceText,
            SpeedOrPaceText = showPace
                ? (isMonthPeriod ? model.MonthPaceText : model.WeekPaceText)
                : (isMonthPeriod ? model.MonthSpeedText : model.WeekSpeedText),
            ShortStatisticsText = GenerateShortStatisticsText(model, isMonthPeriod),
            LastPeriodComparisonText = GenerateLastPeriodComparisonText(model, isMonthPeriod)
        };
    }

    /// <summary>
    /// Генерация текста короткой статистики на главной. TODO: в зависимости от настроек в профайле
    /// </summary>
    /// <remarks>
    /// Отображаем: количество тренировок, общая их продолжительность и пройденный путь 
    /// </remarks>
    /// <param name="model"></param>
    /// <param name="isMonthPeriod"></param>
    /// <returns></returns>
    private static string GenerateShortStatisticsText(WorkoutStatisticsModel model, bool isMonthPeriod)
    {
        return isMonthPeriod
            ? $"{model.WorkoutsThatMonth.FormatTrainingsCount()} · {(int)model.TimeThatMonth.TotalHours:D2} ч {model.TimeThatMonth:mm} мин · {model.DistanceThatMonth / 1000.0:F1} км"
            : $"{model.WorkoutsThatWeek.FormatTrainingsCount()} · {(int)model.TimeThatWeek.TotalHours:D2} ч {model.TimeThatWeek:mm} мин · {model.DistanceThatWeek / 1000.0:F1} км";
    }

    /// <summary>
    /// Формирование строки, показывающей разницу в показаниях тренировок за этот и предыдущий период TODO: сделать тип показания в зависимости от настроек в профайле пользователя
    /// </summary>
    /// <param name="model"></param>
    /// <param name="isMonthPeriod"></param>
    /// <returns></returns>
    public static string GenerateLastPeriodComparisonText(WorkoutStatisticsModel model, bool isMonthPeriod)
    {
        var difference = isMonthPeriod
            ? (int)Math.Round((model.TimeThatMonth - model.TimeLastMonth).TotalMinutes)
            : (int)Math.Round((model.TimeThatWeek - model.TimeLastWeek).TotalMinutes);
        return TextUtils.FormatPeriodComparison(Math.Abs(difference).ToString(), difference > 0, "мин.", isMonthPeriod);
    }
}
