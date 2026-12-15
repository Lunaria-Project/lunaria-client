using Lunaria;
using UnityEngine;
using UnityEngine.EventSystems;

public class UserHp : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] SimpleGauge[] _hpGauges;
    [SerializeField] LayoutSwitcher _layoutSwitcher;
    [SerializeField] GameObject _hoverObject;

    private const string NormalLayoutKey = "Normal";
    private const string Under50LayoutKey = "Under50";
    private const string Under20LayoutKey = "Under20";
    private const float Under50Ratio = 0.5f;
    private const float Under20Ratio = 0.2f;

    protected void OnEnable()
    {
        UserData.Instance.OnUserHpChanged -= Refresh;
        UserData.Instance.OnUserHpChanged += Refresh;
        _hoverObject.SetActive(false);
        Refresh();
    }

    protected void OnDisable()
    {
        UserData.Instance.OnUserHpChanged -= Refresh;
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
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _hoverObject.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _hoverObject.SetActive(false);
    }
}
