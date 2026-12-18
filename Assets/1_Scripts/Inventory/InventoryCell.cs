using System;
using Lunaria;
using UnityEngine;
using UnityEngine.EventSystems;

public class InventoryCell : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    [SerializeField] private Image[] _images;
    [SerializeField] private GameObject[] _quantityTextObjects;
    [SerializeField] private Text[] _quantityTexts;
    [SerializeField] private LayoutSwitcher _layoutSwitcher;

    private const string LockedLayoutKey = "Locked";
    private const string EmptyLayoutKey = "Empty";
    private const string IdleLayoutKey = "Idle";
    private const string SelectedLayoutKey = "Selected";
    private const string NewLayoutKey = "New";

    public int ItemDataId { get; private set; }
    private int _index;
    private Action<int> _onClickAction;
    private Action<int> _onDoubleClickAction;
    private Action<InventoryCell> _onBeginDragAction;
    private Action _onEndDragAction;

    public void SetClickAction(Action<int> onClickAction)
    {
        _onClickAction = onClickAction;
    }

    public void SetDoubleClickAction(Action<int> onDoubleClickAction)
    {
        _onDoubleClickAction = onDoubleClickAction;
    }

    public void SetDragAction(Action<InventoryCell> onBeginDrag, Action onEndDrag)
    {
        _onBeginDragAction = onBeginDrag;
        _onEndDragAction = onEndDrag;
    }

    public void SetData(int index, int itemId, long quantity, bool isSelected)
    {
        _index = index;
        ItemDataId = itemId;

        var itemData = GameData.Instance.GetItemData(itemId);
        _images.SetActiveAll(true);
        _images.SetSprites(ResourceManager.Instance.LoadSprite(itemData.IconResourceKey));
        _quantityTextObjects.SetActiveAll(true);
        _quantityTexts.SetTexts(quantity.ToPrice());

        var isNew = !UserData.Instance.CheckedNewItemIds.Contains(itemId);
        if (isSelected)
        {
            _layoutSwitcher.SetLayout(SelectedLayoutKey);
        }
        else if (isNew)
        {
            _layoutSwitcher.SetLayout(NewLayoutKey);
        }
        else
        {
            _layoutSwitcher.SetLayout(IdleLayoutKey);
        }
    }

    public void SeyEmpty()
    {
        _index = -1;
        ItemDataId = 0;
        _images.SetActiveAll(false);
        _quantityTextObjects.SetActiveAll(false);
        _layoutSwitcher.SetLayout(EmptyLayoutKey);
    }

    public void SetLocked(bool isLocked)
    {
        SeyEmpty();
        _layoutSwitcher.SetLayout(isLocked ? LockedLayoutKey : EmptyLayoutKey);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (ItemDataId == 0) return;
        _onBeginDragAction?.Invoke(this);
    }

    public void OnDrag(PointerEventData eventData) { }

    public void OnEndDrag(PointerEventData eventData)
    {
        _onEndDragAction?.Invoke();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (ItemDataId == 0) return;
        if (eventData.clickCount < 2) return;
        _onDoubleClickAction?.Invoke(_index);
    }

    public void OnClickButton()
    {
        _onClickAction?.Invoke(_index);
    }
}