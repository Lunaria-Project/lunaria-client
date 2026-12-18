using Lunaria;
using UnityEngine;

public class TopTimeUI : MonoBehaviour
{
    [SerializeField] RectTransform _timeBackground;
    [SerializeField] float _defaultTimeBackgroundZRotation;
    [SerializeField] Text _currentTimeText;
    [SerializeField] LayoutSwitcher _layoutSwitcher;
    
    private const string DayLayoutKey = "Day";
    private const string NightLayoutKey = "Night";

    protected void OnEnable()
    {
        GameTimeManager.Instance.OnIntervalChanged -= OnTimeChanged;
        GameTimeManager.Instance.OnIntervalChanged += OnTimeChanged;
        GameTimeManager.Instance.OnTimeSecondsChanged -= OnTimeSecondsChanged;
        GameTimeManager.Instance.OnTimeSecondsChanged += OnTimeSecondsChanged;
        OnTimeChanged();
    }

    protected void OnDisable()
    {
        if (!GameTimeManager.HasInstance) return;
        GameTimeManager.Instance.OnIntervalChanged -= OnTimeChanged;
        GameTimeManager.Instance.OnTimeSecondsChanged -= OnTimeSecondsChanged;
    }

    private void OnTimeSecondsChanged()
    {
        var normalizedTime = GameTimeManager.Instance.CurrentGameTime.TotalSeconds / (float)TimeUtil.SecondsPerDay;
        var rotationZ = normalizedTime * 360f + _defaultTimeBackgroundZRotation;
        _timeBackground.localRotation = Quaternion.Euler(0f, 0f, rotationZ);
    }

    private void OnTimeChanged()
    {
        var currentGameTime = GameTimeManager.Instance.CurrentGameTime;
        _currentTimeText.SetText(TimeUtil.GameTimeToStringForTopUI(currentGameTime));
        var currentHours = TimeUtil.SecondsToHours(currentGameTime.TotalSeconds);
        _layoutSwitcher.SetLayout(currentHours >= TimeUtil.NightStartHours ? NightLayoutKey : DayLayoutKey);
    }
}