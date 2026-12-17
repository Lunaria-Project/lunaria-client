using Cysharp.Threading.Tasks;
using UnityEngine;

public class LunariaDefaultPanel : Panel<LunariaDefaultPanel>
{
    [SerializeField] private InventoryQuickBlock _quickBlock;
    [SerializeField] private FamiliarSlotGroup _familiarSlotGroup;
    [SerializeField] private GameObject _shoppingSquareButton;

    protected void Awake()
    {
        _quickBlock.SetClickAction(OnQuickSlotClick);
        _quickBlock.SetDoubleClickAction(OnQuickSlotDoubleClick);
    }

    protected override void OnShow(params object[] args)
    {
        var mapType = (MapType)args.GetAtWithError(0);

        _quickBlock.Init();
        _familiarSlotGroup.OnShow();

        _shoppingSquareButton.SetActive(mapType == MapType.Myhome);
    }

    protected override void OnHide()
    {
        _familiarSlotGroup.OnHide();
    }

    public void OnShoppingSquareButtonClick()
    {
        GlobalManager.Instance.ShortcutInvoke(ShortcutType.ShoppingSquare).Forget();
    }

    private void OnQuickSlotClick(int index) { }

    private void OnQuickSlotDoubleClick(int index)
    {
        var itemId = UserData.Instance.GetQuickSlotItemId(index);
        if (itemId == 0) return;
        ItemUseManager.Instance.Use(itemId);
    }
}