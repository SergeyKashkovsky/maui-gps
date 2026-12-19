namespace BurnOffTheFat.Common.Enums;
/// <summary>
/// Тип тренировки
/// </summary>
public enum WorkoutType
{
    /// <summary>
    /// ходьба
    /// </summary>
    Walking = 0,
    /// <summary>
    /// бег
    /// </summary>
    Running = 1,
    /// <summary>
    /// велосипед
    /// </summary>
    Cycling = 2,
    /// <summary>
    /// авто/мото
    /// </summary>
    Motorized = 3,   
    /// <summary>
    /// Интервальный бег
    /// </summary>
    //IntervalRunning = 4 TODO: другие типы тренировок добавляем тут
}