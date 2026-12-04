using BurnOffTheFat.Common.Enums;
using BurnOffTheFat.Common.Utils;
using BurnOffTheFat.Core.Events;
using BurnOffTheFat.Core.Interfaces;
using BurnOffTheFat.Core.Services;
using BurnOffTheFat.Core.Utils;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace GpsTrackerPrototype.ViewModels;

/// <summary>
/// МОдель представления окна тренировки
/// </summary>
[QueryProperty(nameof(CurrentSpeedMode), "SpeedMode")]
public partial class TrainingViewModel : ObservableObject, IQueryAttributable, IDisposable
{
    private readonly CurrentUserService _userService;
    private readonly TrackRecordingCoordinator _coordinator;
    private readonly IGpsLocationService _gpsService;
    private IDispatcherTimer? _uiTimer;
    private DateTime _startTime;

    
    
    private TimeSpan _elapsedTimeSpan;
    /// <summary>
    /// Текущий режим тренировки
    /// </summary>
    [ObservableProperty]
    private SpeedMode _currentSpeedMode;

    public TrainingViewModel(
        CurrentUserService userService,
        TrackRecordingCoordinator coordinator,
        IGpsLocationService gpsService)
    {
        _userService = userService;
        _coordinator = coordinator;
        _gpsService = gpsService;

        // Подписываемся на обновление телеметрии в UI
        _gpsService.LocationReceived += OnLocationReceived;
    }

    /// <summary>
    /// Вызывается автоматически при навигации через Shell.Current.GoToAsync
    /// </summary>
    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("SpeedMode", out var modeObj) && modeObj is SpeedMode mode)
        {
            CurrentSpeedMode = mode;
        }

        await StartWorkoutSessionAsync();
    }

    /// <summary>
    /// Запуск сессии тренировки
    /// </summary>
    /// <returns></returns>
    private async Task StartWorkoutSessionAsync()
    {
        if (_coordinator.IsRecording) return;

        var user = _userService.CurrentUser ?? await _userService.InitializeAsync();

        var title = $"Тренировка {DateTime.Now:dd.MM.yyyy HH:mm}"; //TODO: заменить, в зависимости от типа  тренировки
        var started = await _coordinator.StartWorkoutAsync(user, title, CurrentSpeedMode);

        if (!started)
        {
            await Shell.Current.DisplayAlertAsync("Ошибка GPS", "Не удалось запустить отслеживание местоположения.", "ОК");
            await Shell.Current.GoToAsync("..");
            return;
        }

        IsRecording = true;
        _startTime = DateTime.UtcNow;
        StartUiTimer();
    }

    /// <summary>
    /// Запуск таймера для отображения
    /// </summary>
    private void StartUiTimer()
    {
        _uiTimer = Application.Current?.Dispatcher.CreateTimer();
        if (_uiTimer != null)
        {
            _uiTimer.Interval = TimeSpan.FromSeconds(1);
            _uiTimer.Tick += TimerCallBack;//(s, e) => _elapsedTimeSpan = DateTime.UtcNow - _startTime;
            _uiTimer.Start();
        }
    }

    /// <summary>
    /// Коллбек таймера для отображения времени тренировки
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void TimerCallBack(object? sender, EventArgs e)
    {
        _elapsedTimeSpan = DateTime.UtcNow - _startTime;
        ElapsedTime = _elapsedTimeSpan.ToString(@"hh\:mm\:ss");
    }

    #region Свойства для отображения
    [ObservableProperty]
    private bool _isRecording;

    [ObservableProperty]
    private double _distanceMeters;

    [ObservableProperty]
    private double _currentSpeedKmH;

    [ObservableProperty]
    private double _totalAscentM;
    [ObservableProperty]
    private double _totalDescentM;

    [ObservableProperty]
    private string _elapsedTime = "00:00:00";
    /// <summary>
    /// Текущая скорость
    /// </summary>
    [ObservableProperty]
    private string _currentSpeedKmHText = "Скорость: 0 км/ч";
    /// <summary>
    /// Текущий темп
    /// </summary>
    [ObservableProperty]
    private string _currentPaceText = "Темп: - мин/км";
    /// <summary>
    /// Расстояние
    /// </summary>
    [ObservableProperty]
    private string _totalDistanceMText = "Путь: 0 м";
    /// <summary>
    /// Точность GPS
    /// </summary>
    [ObservableProperty]
    private string _gpsAccuracyText = "Погрешность GPS: Определение...";
    [ObservableProperty]
    private string _recordedPointsText = "Записано точек: 0";

    
    #endregion

    /// <summary>
    /// Обработчик получения данных от сервиса GPS
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void OnLocationReceived(object? sender, LocationPointEventArgs e)
    {
        // Обновляем свойства на главном потоке для привязок в XAML
        MainThread.BeginInvokeOnMainThread(() =>
        {
            DistanceMeters = _gpsService.TotalDistance;
            CurrentSpeedKmH = _gpsService.CurrentSpeedKmH;
            TotalAscentM = _gpsService.TotalAscentM;
        });
        
        GpsAccuracyText = $"Погрешность GPS: {e.Location.Accuracy:F0} м";
        var currentSpeedKmH = (e.Location.Speed.HasValue ? e.Location.Speed.Value : 0) * 3.6;
        var currentPaseMinKmText = PaceFormatter.Format(currentSpeedKmH);
        CurrentSpeedKmHText = $"Скорость {currentSpeedKmH:F2} км/ч";
        CurrentPaceText = $"Темп: {currentPaseMinKmText} мин/км";
        TotalDistanceMText = $"Путь: {e.TotalDistanceM} м";
        RecordedPointsText = $"Записано точек: {e.PointCount}";
    }

    /// <summary>
    /// Обработка нажатия на кнопку остановки тренировки
    /// </summary>
    /// <returns></returns>
    [RelayCommand]
    public async Task StopAsync()
    {
        if (!IsRecording) return;

        bool confirm = await Shell.Current.DisplayAlertAsync(
            "Завершение",
            "Завершить и сохранить текущую тренировку?",
            "Да", "Отмена");

        if (!confirm) return;

        _uiTimer?.Stop();
        await _coordinator.StopWorkoutAsync();
        IsRecording = false;

        // Возвращаемся на главный экран
        await Shell.Current.GoToAsync("..");
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        _uiTimer?.Stop();
        _gpsService.LocationReceived -= OnLocationReceived;
    }
}
