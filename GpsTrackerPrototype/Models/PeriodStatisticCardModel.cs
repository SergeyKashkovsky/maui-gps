using BurnOffTheFat.Common.Enums;
using BurnOffTheFat.Common.Models;
using BurnOffTheFat.Common.Services;

namespace GpsTrackerPrototype.Models;

/// <summary>
/// Карточка статистики по одному виду активности для выбранного периода (неделя или месяц)
/// </summary>
public sealed class PeriodStatisticCardModel
{
    /// <summary>
    /// Тип тренировки
    /// </summary>
    public SpeedMode SpeedMode { get; init; }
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
    /// Создание данных для представления из модели тренировок определенного типа
    /// </summary>
    /// <param name="model"></param>
    /// <param name="isMonthPeriod"></param>
    /// <returns></returns>
    public static PeriodStatisticCardModel FromModel(WorkoutStatisticsModel model, bool isMonthPeriod)
    {
        // TODO: костыль для кратекости, должен быть Switch для типов тренировок
        var showPace = model is not CommonStatisticsService && model.SpeedMode == SpeedMode.Running;

        return new PeriodStatisticCardModel
        {
            SpeedMode = model.SpeedMode,
            WorkoutsText = isMonthPeriod ? model.MonthWorkoutsText : model.WeekWorkoutsText,
            TimeText = isMonthPeriod ? model.MonthTimeText : model.WeekTimeText,
            DistanceText = isMonthPeriod ? model.MonthDistanceText : model.WeekDistanceText,
            SpeedOrPaceText = showPace
                ? (isMonthPeriod ? model.MonthPaceText : model.WeekPaceText)
                : (isMonthPeriod ? model.MonthSpeedText : model.WeekSpeedText)
        };
    }
}
