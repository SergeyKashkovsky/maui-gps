using BurnOffTheFat.Common.Enums;
using BurnOffTheFat.Common.Extensions;
using BurnOffTheFat.Common.Interfaces;
using BurnOffTheFat.Common.Models;
using BurnOffTheFat.Common.Models.Dto;
using BurnOffTheFat.Common.Services;
using BurnOffTheFat.Core.Interfaces;
using BurnOffTheFat.Core.Models;
using BurnOffTheFat.Core.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GpsTrackerPrototype.Converters;
using GpsTrackerPrototype.Models;
using Microsoft.Extensions.Logging;
using System.Collections.ObjectModel;
using System.Globalization;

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
    /// Карточка подробной статистики для выбранного периода и таба активности
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CollapsedStatisticsComparsion))]
    [NotifyPropertyChangedFor(nameof(CollapsedStatisticsTitle))]
    [NotifyPropertyChangedFor(nameof(CurrentTimeText))]
    [NotifyPropertyChangedFor(nameof(CurrentDistanceText))]
    [NotifyPropertyChangedFor(nameof(CurrentSpeedOrPaceText))]
    private PeriodStatisticCardModel? _currentStatisticCard;

    /// <summary>
    /// Текст для отображения общего времени тренировок для выбранного интервала в развернутом блоке статистики
    /// </summary>
    public string CurrentTimeText => CurrentStatisticCard?.TimeText ?? "Время: 00:00:00 (0 мин.)";
    /// <summary>
    /// Текст для отображения общего пройденного пути в развернутом блоке статистики
    /// </summary>
    public string CurrentDistanceText => CurrentStatisticCard?.DistanceText ?? "Расстояние: 0,00 км (0,000 км.)";
    /// <summary>
    /// Текст для отображения средней скорости или темпа запериод в развернутом блоке статистики
    /// </summary>
    public string CurrentSpeedOrPaceText => CurrentStatisticCard?.SpeedOrPaceText ?? "Скорость: 0,00 км/ч (0,00 км/ч)";

    /// <summary>
    /// Коллекция режимов тренировки для отображения в выпадающем списке
    /// </summary>
    public IReadOnlyList<WorkoutType> WorkoutTypes { get; } =
        Enum.GetValues<WorkoutType>();

    /// <summary>
    /// Горизонтальный список табов фильтрации: "Все" + типы тренировок
    /// </summary>
    public ObservableCollection<ActivityFilterTabModel> ActivityTabs { get; } = [];

    /// <summary>
    /// Кешированные карточки тренировок
    /// </summary>
    private List<TrainingCardModel> _allTrainingCards = [];
    
    /// <summary>
    /// Список моделей для списка тренировок
    /// </summary>
    [ObservableProperty]
    private IReadOnlyList<TrainingCardModel> _trainings = [];

    /// <summary>
    /// Активный таб фильтрации ("Все" или конкретный SpeedMode)
    /// </summary>
    [ObservableProperty]
    private ActivityFilterTabModel? _selectedActivityTab;

    /// <summary>
    /// Список карточек статистики по типам активности для выбранного периода
    /// </summary>
    public ObservableCollection<PeriodStatisticCardModel> PeriodStatistics { get; } = [];

    /// <summary>
    /// Выбранный режим скорости
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsSetDefaultModeVisible))]
    private WorkoutType _selectedWorkoutType = WorkoutType.Walking;

    /// <summary>
    /// Выбран ли период "Месяц" (false — "Неделя", true — "Месяц")
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsWeekSelected))]
    [NotifyPropertyChangedFor(nameof(CollapsedStatisticsTitle))]
    [NotifyPropertyChangedFor(nameof(CollapsedStatisticsComparsion))]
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
    /// Текст в заголовке свёрнутого блока статистики (зависит от выбранного таба и периода)
    /// </summary>
    public string CollapsedStatisticsTitle =>
        CurrentStatisticCard?.ShortStatisticsText ?? "0 тренировок";
    /// <summary>
    /// Текст под заголовком свёрнутого блока статистики (зависит от выбранного таба и периода)
    /// </summary>
    public string CollapsedStatisticsComparsion =>
        CurrentStatisticCard?.LastPeriodComparisonText ?? "";


    /// <summary>
    /// Определяет, нужно ли показывать кнопку "Установить по умолчанию"
    /// </summary>
    public bool IsSetDefaultModeVisible =>
        CurrentProfile != null && SelectedWorkoutType != CurrentProfile.FastTrainingMode;

    /// <summary>
    /// Инициализирует табы фильтрации: сначала "Все", затем все значения SpeedMode
    /// </summary>
    private void BuildActivityTabs()
    {
        ActivityTabs.Clear();
        if (_allTrainingCards.Count == 0) return;

        var speedModes = _allTrainingCards.Select(x => x.TrainingType).Distinct();
        if (speedModes.Count() < 2) return;

        var allTab = new ActivityFilterTabModel
        {
            Mode = null,
            Title = "Все",
            IsSelected = true
        };
        
        ActivityTabs.Add(allTab);
        SelectedActivityTab = allTab;

        var converter = new WorkoutTypeToDisplayConverter();
        
        foreach (var mode in speedModes)
        {
            var title = converter.Convert(mode, typeof(string), null, CultureInfo.CurrentCulture)?.ToString()
                        ?? mode.ToString();
            
            ActivityTabs.Add(new ActivityFilterTabModel
            {
                Mode = mode,
                Title = title,
                IsSelected = false
            });
        }
    }

    /// <summary>
    /// Вызывается при появлении MainPage (например, в OnAppearing)
    /// </summary>
    [RelayCommand]
    public async Task InitializeAsync()
    {
        if (CurrentProfile == null)
        {
            CurrentProfile = await _userService.InitializeAsync();
            SelectedWorkoutType = CurrentProfile.FastTrainingMode;
            OnPropertyChanged(nameof(SelectedWorkoutType));
            _gpsService.SpeedMode = SelectedWorkoutType.ToSpeedMode();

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
    /// Обработчик выбора таба типа тренировки ("Все" или конкретный режим)
    /// </summary>
    [RelayCommand]
    private void SelectActivityTab(ActivityFilterTabModel? tab)
    {
        if (tab == null || SelectedActivityTab == tab) return;

        SelectedActivityTab?.IsSelected = false;

        tab.IsSelected = true;
        SelectedActivityTab = tab;
        ApplyFilterAndRefreshView();
    }

    /// <summary>
    /// Переключает период статистики на "Неделя"
    /// </summary>
    [RelayCommand]
    private void SelectWeekPeriod()
    {
        if (!IsMonthSelected) return;
        IsMonthSelected = false;
        UpdateCurrentStatisticCard();
    }

    /// <summary>
    /// Обработчик нажатия на блок со статистикой: устанавливает или снимает флаг развернутого состояния блока
    /// </summary>
    [RelayCommand]
    private void ToggleStatisticsExpanded()
    {
        IsStatisticsExpanded = !IsStatisticsExpanded;
    }

    /// <summary>
    /// Переключает период статистики на "Месяц"
    /// </summary>
    [RelayCommand]
    private void SelectMonthPeriod()
    {
        if (IsMonthSelected) return;
        IsMonthSelected = true;
        UpdateCurrentStatisticCard();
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

        // кешируем карточки при загрузке из БД
        _allTrainingCards = [.. _loadedTracks.Select(TrainingCardModel.FromTrack)];

        _statisticsService = new CommonStatisticsService(_loadedTracks, CurrentProfile.FastTrainingMode, now);
        
        BuildActivityTabs();
        ApplyFilterAndRefreshView();
    }

    /// <summary>
    /// Обновляет статистику и список тренировок в соответствии с выбранным табом активности
    /// </summary>
    private void ApplyFilterAndRefreshView()
    {
        UpdateCurrentStatisticCard();

        var selectedMode = SelectedActivityTab?.Mode;

        Trainings = selectedMode == null
            ? _allTrainingCards
            : [.. _allTrainingCards.Where(c => c.TrainingType == selectedMode.Value)];
    }

    /// <summary>
    /// Формирует карточку статистики для выбранного таба активности и периода
    /// </summary>
    private void UpdateCurrentStatisticCard()
    {
        var selectedMode = SelectedActivityTab?.Mode;

        if (_statisticsService == null)
        {
            CurrentStatisticCard = null;
            return;
        }

        // Если выбрано "Все" (null) — берём сам _statisticsService (общая статистика),
        // иначе ищем модель конкретного типа (или создаём пустую, если тренировок этого типа ещё нет)
        WorkoutStatisticsModel targetModel = selectedMode == null
            ? _statisticsService
            : _statisticsService.WorkoutTypes?.FirstOrDefault(x => x.SpeedMode == selectedMode.Value)
              ?? new WorkoutStatisticsModel([], selectedMode.Value);

        CurrentStatisticCard = PeriodStatisticCardModel.FromModel(targetModel, IsMonthSelected);
    }

    /// <summary>
    /// Обработчик выбора режима скорости
    /// </summary>
    partial void OnSelectedWorkoutTypeChanged(WorkoutType value)
    {
        _gpsService.SpeedMode = value.ToSpeedMode();
    }

    /// <summary>
    /// Сохраняет выбранный режим как режим по умолчанию в профиле пользователя
    /// </summary>
    [RelayCommand]
    private async Task SetDefaultWorkoutTypeAsync()
    {
        if (CurrentProfile == null)
            return;
        await _userService.UpdateFastTrainingModeAsync(SelectedWorkoutType);
        CurrentProfile.FastTrainingMode = SelectedWorkoutType;
        OnPropertyChanged(nameof(IsSetDefaultModeVisible));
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
        await Shell.Current.GoToAsync(nameof(Views.TrainingPage),
        new Dictionary<string, object>
        {
            ["WorkoutType"] = SelectedWorkoutType
        });
    }
}