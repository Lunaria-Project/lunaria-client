using Lunaria;
using UnityEngine;
using UnityEngine.EventSystems;

public class UserHp : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] SimpleGauge[] _hpGauges;
    [SerializeField] LayoutSwitcher _layoutSwitcher;

    private const string NormalLayoutKey = "Normal";
    private const string Under50LayoutKey = "Under50";
    private const string Under20LayoutKey = "Under20";
    private const float Under50Ratio = 0.5f;
    private const float Under20Ratio = 0.2f;

    private bool _isPointerOver;

    protected void OnEnable()
    {
        UserData.Instance.OnUserHpChanged -= Refresh;
        UserData.Instance.OnUserHpChanged += Refresh;
        Refresh();
    }

    protected void OnDisable()
    {
        UserData.Instance.OnUserHpChanged -= Refresh;
        HideTooltip();
    }

    private void Refresh()
    {
        var hp = UserData.Instance.UserHp;
        var maxHp = UserData.Instance.MaxUserHp;
        var hpRatio = maxHp <= 0 ? 0 : (float)hp / maxHp;
        foreach (var hpGauge in _hpGauges)
        {
            hpGauge.maxValue = maxHp;
            hpGauge.value = hp;
        }
        _layoutSwitcher.SetLayout(hpRatio switch
        {
            < Under20Ratio => Under20LayoutKey,
            < Under50Ratio => Under50LayoutKey,
            _              => NormalLayoutKey,
        });

        if (_isPointerOver)
        {
            ShowTooltip();
        }
    }

    private void ShowTooltip()
    {
        GlobalManager.Instance.ShowTooltip($"{UserData.Instance.UserHp}/{UserData.Instance.MaxUserHp}");
    }

    private void HideTooltip()
    {
        if (!_isPointerOver) return;

        _isPointerOver = false;
        if (!GlobalManager.HasInstance) return;
        GlobalManager.Instance.HideTooltip();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _isPointerOver = true;
        ShowTooltip();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        HideTooltip();
    }
}
