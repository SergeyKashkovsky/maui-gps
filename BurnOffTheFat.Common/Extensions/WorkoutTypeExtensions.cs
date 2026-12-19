using BurnOffTheFat.Common.Enums;

namespace BurnOffTheFat.Common.Extensions;

/// <summary>
/// Преобразования типов тренировок
/// </summary>
public static class WorkoutTypeExtensions
{
    /// <summary>
    /// Преобразовать в режим скорости
    /// </summary>
    /// <param name="workoutType"></param>
    /// <returns></returns>
    public static SpeedMode ToSpeedMode(this WorkoutType workoutType) => workoutType switch
    {
        WorkoutType.Walking => SpeedMode.Walking,
        WorkoutType.Running => SpeedMode.Running,
        WorkoutType.Cycling => SpeedMode.Cycling,
        WorkoutType.Motorized => SpeedMode.Motorized,
        _ => SpeedMode.Running
    };
}
