using BurnOffTheFat.Common.Enums;
using System.Globalization;

namespace GpsTrackerPrototype.Converters;

/// <summary>
/// Преобразование режима тренировки в текст, отображаемый на экране приложения
/// </summary>
public sealed class WorkoutTypeToDisplayConverter : IValueConverter
{
    /// <inheritdoc/>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value is WorkoutType mode
            ? mode switch
            {
                WorkoutType.Walking => "ходьба",
                WorkoutType.Running => "бег",
                WorkoutType.Cycling => "велосипед",
                WorkoutType.Motorized => "авто/мото",
                _ => mode.ToString()
            }
            : string.Empty;
    /// <inheritdoc/>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}