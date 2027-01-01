using Cysharp.Threading.Tasks;
using UnityEngine;

public class ShoppingSquarePanel : Panel<ShoppingSquarePanel>
{
    [SerializeField] private GameObject _shortcutButton;

    private ShortcutZone _shortcutZone;

    protected void Update()
    {
        RefreshShortcutButton();
    }

    protected override void OnShow(params object[] args)
    {
        _shortcutZone = MapManager.Instance.CurrentMap is ShoppingSquareMap map ? map.ShortcutZone : null;
        RefreshShortcutButton();
    }

    protected override void OnHide() { }

    private void RefreshShortcutButton()
    {
        _shortcutButton.SetActive(_shortcutZone != null && _shortcutZone.IsTriggerIn);
    }

    public void OnShortcutButtonClick()
    {
        GlobalManager.Instance.ShortcutInvoke(_shortcutZone.ShortcutType).Forget();
    }
}
