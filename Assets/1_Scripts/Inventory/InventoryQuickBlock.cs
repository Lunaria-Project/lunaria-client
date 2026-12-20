using System;
using UnityEngine;

public class InventoryQuickBlock : MonoBehaviour
{
    [SerializeField] private InventoryQuickSlot[] _quickSlots;
    [SerializeField] private bool _showInventoryButton;
    [SerializeField] private GameObject _inventoryButton;

    private bool _isInitialized;

    public void SetClickAction(Action<int> onClickAction)
    {
        foreach (var quickSlot in _quickSlots)
        {
            quickSlot.SetClickAction(onClickAction);
        }
    }

    public void SetDoubleClickAction(Action<int> onDoubleClickAction)
    {
        foreach (var quickSlot in _quickSlots)
        {
            quickSlot.SetDoubleClickAction(onDoubleClickAction);
        }
    }

    public void SetDragAction(Action<int> onBeginDrag, Action onEndDrag, Action<int> onDropAction)
    {
        foreach (var quickSlot in _quickSlots)
        {
            quickSlot.SetDragAction(onBeginDrag, onEndDrag, onDropAction);
        }
    }

    protected void OnEnable()
    {
        UserData.Instance.OnQuickSlotChanged -= Refresh;
        UserData.Instance.OnQuickSlotChanged += Refresh;
        UserData.Instance.OnItemQuantityChanged -= OnItemQuantityChanged;
        UserData.Instance.OnItemQuantityChanged += OnItemQuantityChanged;
        Refresh();
    }

    protected void OnDisable()
    {
        UserData.Instance.OnQuickSlotChanged -= Refresh;
        UserData.Instance.OnItemQuantityChanged -= OnItemQuantityChanged;
    }

    private void OnItemQuantityChanged(int itemId)
    {
        Refresh();
    }

    public void Init()
    {
        var maxSlotCount = GameSetting.Instance.MaxQuickSlotCount;
        LogManager.Assert(_quickSlots.Length >= maxSlotCount, $"InventoryQuickBlock: QuickSlot count({_quickSlots.Length}) must be >= MaxQuickSlotCount({maxSlotCount})");

        for (var i = 0; i < _quickSlots.Length; i++)
        {
            _quickSlots[i].gameObject.SetActive(i < maxSlotCount);
            _quickSlots[i].SetSlotIndex(i);
        }

        _isInitialized = true;
        Refresh();
    }

    public void Refresh()
    {
        if (!_isInitialized) return;

        var unlockedCount = UserData.Instance.UnlockedQuickSlotCount;
        var maxSlotCount = GameSetting.Instance.MaxQuickSlotCount;

        for (var i = 0; i < maxSlotCount; i++)
        {
            if (i >= unlockedCount)
            {
                _quickSlots[i].SetLocked(true);
                continue;
            }

            _quickSlots[i].SetLocked(false);
            _quickSlots[i].Refresh();
        }
        _inventoryButton.SetActive(_showInventoryButton);
    }
    
    public void OnInventoryButtonClick()
    {
        PopupManager.Instance.ShowPopupWithEmptyParameter(PopupManager.Type.Inventory);
    }
}
