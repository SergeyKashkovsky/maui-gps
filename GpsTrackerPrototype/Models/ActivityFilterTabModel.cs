using BurnOffTheFat.Common.Enums;
using CommunityToolkit.Mvvm.ComponentModel;

namespace GpsTrackerPrototype.Models;

/// <summary>
/// Модель таба фильтрации по типу активности ("Все" или конкретный режим)
/// </summary>
public partial class ActivityFilterTabModel : ObservableObject
{
    /// <summary>
    /// Фильтр по режиму (null означает "Все")
    /// </summary>
    public WorkoutType? Mode { get; init; }

    /// <summary>
    /// Отображаемый текст таба
    /// </summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>
    /// Выбран ли данный таб в текущий момент
    /// </summary>
    [ObservableProperty]
    private bool _isSelected;
}
