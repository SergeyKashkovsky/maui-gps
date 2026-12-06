using BurnOffTheFat.Common.Enums;
using BurnOffTheFat.Common.Interfaces;
using BurnOffTheFat.Common.Models.Dto;
using BurnOffTheFat.Common.Services;
using BurnOffTheFat.Core.Interfaces;
using BurnOffTheFat.Core.Models;
using BurnOffTheFat.Core.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GpsTrackerPrototype.Models;
using Microsoft.Extensions.Logging;
using System.Collections.ObjectModel;
using System.Text.Json;

namespace GpsTrackerPrototype.ViewModels;

/// <summary>
/// Модель представления главного окна
/// </summary>
public partial class MainViewModel : ObservableObject
{
    private readonly CurrentUserService _userService;
    private readonly TrackRecordingCoordinator _coordinator;
    private readonly IGpsLocationService _gpsService;
    private readonly ITrackRepository _trackRepository;
    private readonly ILogger<MainViewModel> _logger;

    private List<Track> _loadedTracks = new();
    private CommonStatisticsService? _statisticsService;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsSetDefaultModeVisible))]
    private UserProfile? _currentProfile;

    public MainViewModel(CurrentUserService userService,
        TrackRecordingCoordinator coordinator,
        IGpsLocationService gpsService,
        ITrackRepository trackRepository,
        ILogger<MainViewModel> logger)
    {
        _userService = userService;
        _coordinator = coordinator;
        _gpsService = gpsService;
        _trackRepository = trackRepository;
        _logger = logger;
    }

    /// <summary>
    /// Коллекция режимов тренировки для отображения в выпадающем списке
    /// </summary>
    public IReadOnlyList<SpeedMode> SpeedModes { get; } =
        Enum.GetValues<SpeedMode>();

    /// <summary>
    /// Список моделей для списка тренировок
    /// </summary>
    public ObservableCollection<TrainingCardModel> Trainings { get; } = new();

    /// <summary>
    /// Список карточек статистики по типам активности для выбранного периода
    /// </summary>
    public ObservableCollection<PeriodStatisticCardModel> PeriodStatistics { get; } = new();

    /// <summary>
    /// Выбранный режим скорости
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsSetDefaultModeVisible))]
    private SpeedMode _selectedSpeedMode = SpeedMode.Walking;

    /// <summary>
    /// Выбран ли период "Месяц" (false — "Неделя", true — "Месяц")
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsWeekSelected))]
    [NotifyPropertyChangedFor(nameof(CollapsedStatisticsTitle))]
    private bool _isMonthSelected;

    /// <summary>
    /// Выбран ли период "Неделя"
    /// </summary>
    public bool IsWeekSelected => !IsMonthSelected;

    /// <summary>
    /// Состояние раскрытия блока статистики (по умолчанию свёрнут)
    /// </summary>
    [ObservableProperty]
    private bool _isStatisticsExpanded;

    /// <summary>
    /// Текст в заголовке свёрнутого блока статистики
    /// </summary>
    public string CollapsedStatisticsTitle =>
        _statisticsService == null
            ? "Тренировки: 0 (0)"
            : (IsMonthSelected ? _statisticsService.MonthWorkoutsText : _statisticsService.WeekWorkoutsText);

    /// <summary>
    /// Определяет, нужно ли показывать кнопку "Установить по умолчанию"
    /// </summary>
    public bool IsSetDefaultModeVisible =>
        CurrentProfile != null && SelectedSpeedMode != CurrentProfile.FastTrainingMode;

    /// <summary>
    /// Вызывается при появлении MainPage (например, в OnAppearing)
    /// </summary>
    [RelayCommand]
    public async Task InitializeAsync()
    {
        if (CurrentProfile == null)
        {
            CurrentProfile = await _userService.InitializeAsync();
            SelectedSpeedMode = CurrentProfile.FastTrainingMode;
            OnPropertyChanged(nameof(SelectedSpeedMode));
            _gpsService.SpeedMode = SelectedSpeedMode;

            // Проверяем аварийный трек только при старте приложения
            var recoveredTrack = await _coordinator.RecoverUnfinishedTrackAsync(CurrentProfile.Id);
            if (recoveredTrack != null)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Трек восстановлен",
                    $"Предыдущая запись была завершена аварийно. Сохранено {recoveredTrack.TotalDistanceMeters:F0} м.",
                    "ОК");
            }
#if ANDROID
            AndriodPermissionService.CheckAndRequestBatteryOptimizations();
#endif
        }
        await LoadTrainingsAsync();
#if DEBUG
        await SeedDebugTracksIfEmptyAsync();
#endif
    }

    /// <summary>
    /// Заполняет БД тестовыми тренировками в режиме отладки, если база данных пуста
    /// </summary>
    private async Task SeedDebugTracksIfEmptyAsync()
    {
        if (CurrentProfile == null || _loadedTracks.Count > 0)
            return;

        var testTracks = DebugTrackSeedGenerator.Generate(CurrentProfile.Id);
        foreach (var track in testTracks)
        {
            await _trackRepository.CreateTrackAsync(track);
        }

        _logger.LogDebug("В БД добавлено {Count} тестовых тренировок для отладки", testTracks.Count);

        // Перезагружаем список и пересчитываем статистику из БД
        await LoadTrainingsAsync();
    }

    /// <summary>
    /// Переключает период статистики на "Неделя"
    /// </summary>
    [RelayCommand]
    private void SelectWeekPeriod()
    {
        if (!IsMonthSelected) return;
        IsMonthSelected = false;
        RebuildPeriodStatistics();
    }

    /// <summary>
    /// Переключает период статистики на "Месяц"
    /// </summary>
    [RelayCommand]
    private void SelectMonthPeriod()
    {
        if (IsMonthSelected) return;
        IsMonthSelected = true;
        RebuildPeriodStatistics();
    }

    /// <summary>
    /// Загрузка списка тренировок и пересчёт статистики
    /// </summary>
    private async Task LoadTrainingsAsync()
    {
        if (CurrentProfile == null) return;
        var now = DateTime.Now;
        var queryFrom = new DateTime(now.Year, now.Month, 1).AddMonths(-1).AddDays(-7);

        _loadedTracks = await _trackRepository.GetUserTracksAsync(CurrentProfile.Id, queryFrom, now);
        if (_loadedTracks.Count > 0)
            _logger.LogDebug("Из БД получены треки {@items}", _loadedTracks);

        var test = JsonSerializer.Serialize(_loadedTracks);

        RecalculateStatistics(now);

        Trainings.Clear();
        foreach (var item in _loadedTracks)
        {
            Trainings.Add(TrainingCardModel.FromTrack(item));
        }
    }

    /// <summary>
    /// Пересчитать статистику
    /// </summary>
    /// <param name="now"></param>
    private void RecalculateStatistics(DateTime? now = null)
    {
        if (CurrentProfile == null) return;

        _statisticsService = new CommonStatisticsService(_loadedTracks, CurrentProfile.FastTrainingMode, now);
        OnPropertyChanged(nameof(CollapsedStatisticsTitle));
        RebuildPeriodStatistics();
    }

    /// <summary>
    /// Перестроение статистики при переключении режима
    /// </summary>
    private void RebuildPeriodStatistics()
    {
        PeriodStatistics.Clear();
        if (_statisticsService == null) return;

        foreach (var item in _statisticsService.WorkoutTypes!)
        {
            PeriodStatistics.Add(PeriodStatisticCardModel.FromModel(item, IsMonthSelected));
        }
    }

    /// <summary>
    /// Обработчик выбора режима скорости
    /// </summary>
    partial void OnSelectedSpeedModeChanged(SpeedMode value)
    {
        _gpsService.SpeedMode = value;
    }

    /// <summary>
    /// Сохраняет выбранный режим как режим по умолчанию в профиле пользователя
    /// </summary>
    [RelayCommand]
    private async Task SetDefaultSpeedModeAsync()
    {
        if (CurrentProfile == null)
            return;

        await _userService.UpdateFastTrainingModeAsync(SelectedSpeedMode);

        // Обновляем локальное свойство профиля, чтобы кнопка скрылась
        CurrentProfile.FastTrainingMode = SelectedSpeedMode;
        OnPropertyChanged(nameof(IsSetDefaultModeVisible));

        // Пересортировываем статистику под новый предпочтительный режим
        RecalculateStatistics();
    }

    /// <summary>
    /// Обработчик нажатия на кнопку запуска тренировки
    /// </summary>
    /// <returns></returns>
    [RelayCommand]
    private async Task StartAsync()
    {
        CurrentProfile ??= await _userService.InitializeAsync();
        await _gpsService.StartListenAsync();
        // Передаём выбранный режим на вторую страницу через параметр
        await Shell.Current.GoToAsync(nameof(Views.TrainingPage),
            new Dictionary<string, object>
            {
                ["SpeedMode"] = SelectedSpeedMode
            });
    }
}