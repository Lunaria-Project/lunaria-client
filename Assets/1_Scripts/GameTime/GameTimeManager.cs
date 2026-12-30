using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

public class GameTimeManager : SingletonMonoBehaviour<GameTimeManager>
{
    public event Action OnIntervalChanged;
    public event Action OnTimeSecondsChanged;
    public event Action OnEndDay;

    public GameTime CurrentGameTime => _currentGameTime;
    public bool IsInitialized => _isInitialized;
    public bool IsPaused => _pauseLockers.Count > 0;
    public bool IsFinishedByBed { get; private set; }

    private readonly HashSet<Object> _pauseLockers = new();
    private GameTime _currentGameTime;
    private bool _isInitialized;
    private double _currentDaySeconds;
    private int _currentIntervalIndex = -1;
    private int _timeSpeedMultiplier;

    protected override void Update()
    {
        if (!_isInitialized || IsPaused) return;
        if (GameSetting.Instance.RealMinutesPerGameDay <= 0) return;
        if (CutsceneManager.Instance.IsPlaying) return;

        // 현실 Δt → 게임 초 환산: Δt * (게임 하루 길이(초) / 현실 하루 길이(초))
        var gameDaySeconds = GameSetting.Instance.EndGameTimeSeconds - GameSetting.Instance.StartGameTimeSeconds;
        var realDaySeconds = GameSetting.Instance.RealMinutesPerGameDay * TimeUtil.SecondsPerMinute;
        _currentDaySeconds += Time.deltaTime * gameDaySeconds * _timeSpeedMultiplier / (double)realDaySeconds;

        var currentDaySecondsToInt = Mathf.FloorToInt((float)_currentDaySeconds);
        var tenMinuteIndex = TimeUtil.GetTenMinuteIntervalIndex(currentDaySecondsToInt);
        _currentGameTime.SetTime(currentDaySecondsToInt);

        OnTimeSecondsChanged?.Invoke();

        if (_currentIntervalIndex == tenMinuteIndex) return;

        _currentIntervalIndex = tenMinuteIndex;
        OnIntervalChanged?.Invoke();

        if (_currentDaySeconds <= GameSetting.Instance.EndGameTimeSeconds) return;
        Clear();
        OnEndDay?.Invoke();
    }

    public void Clear()
    {
        _isInitialized = false;
        _pauseLockers.Clear();
        _currentGameTime = GameTime.Invalid;
        _currentDaySeconds = 0;
        _currentIntervalIndex = -1;
    }

    public void StartDay()
    {
        var startGameTime = new GameTime();
        startGameTime.SetTime(GameSetting.Instance.StartGameTimeSeconds);

        _timeSpeedMultiplier = 1;
#if LUNARIA_CHEAT
        var userData = ResourceManager.Instance.LoadScriptableObject<UserDataCheatAsset>("user_data_cheat_asset");
        _timeSpeedMultiplier *= userData.TimeSpeedMultiplier <= 0 ? 1 : userData.TimeSpeedMultiplier;
#endif

        _currentGameTime = startGameTime;
        _currentDaySeconds = _currentGameTime.TotalSeconds;
        _currentIntervalIndex = TimeUtil.GetTenMinuteIntervalIndex(_currentGameTime.TotalSeconds);

        _isInitialized = true;
        IsFinishedByBed = false;
        _pauseLockers.Clear();
    }

    public void AddHours(int hours)
    {
        if (!_isInitialized) return;

        _currentDaySeconds += hours * TimeUtil.MinutesPerHour * TimeUtil.SecondsPerMinute;

        var currentDaySecondsToInt = Mathf.FloorToInt((float)_currentDaySeconds);
        _currentGameTime.SetTime(currentDaySecondsToInt);

        var tenMinuteIndex = TimeUtil.GetTenMinuteIntervalIndex(currentDaySecondsToInt);
        if (_currentIntervalIndex != tenMinuteIndex)
        {
            _currentIntervalIndex = tenMinuteIndex;
            OnIntervalChanged?.Invoke();
        }

        OnTimeSecondsChanged?.Invoke();

        if (_currentDaySeconds <= GameSetting.Instance.EndGameTimeSeconds) return;
        Clear();
        OnEndDay?.Invoke();
    }

    public void FinishDayByBed()
    {
        if (!_isInitialized) return;

        IsFinishedByBed = true;
        Clear();
        OnEndDay?.Invoke();
    }

    public void Pause(Object locker)
    {
        if (!_isInitialized) return;
        _pauseLockers.Add(locker);
    }

    public void Resume(Object locker)
    {
        if (!_isInitialized) return;
        _pauseLockers.Remove(locker);
    }
}