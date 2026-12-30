using System;
using System.Collections.Generic;

public partial class UserData // Inventory
{
    public event Action<int> OnItemQuantityChanged;
    public event Action OnQuickSlotChanged;
    public event Action OnEquippedArtifactChanged;

    public long GetItemQuantity(int itemDataId)
    {
        foreach (var (id, quantity) in _userDataInfo.ItemList)
        {
            if (id != itemDataId) continue;
            if (!GameData.Instance.ContainsItemData(id)) continue;
            return quantity;
        }
        return 0;
    }

    public long GetItemQuantity(ItemType itemType)
    {
        foreach (var (id, quantity) in _userDataInfo.ItemList)
        {
            if (!GameData.Instance.TryGetItemData(id, out var itemData)) continue;
            if (itemData.ItemType != itemType) continue;
            return quantity;
        }
        return 0;
    }
    
    public long GetMainCoinCount()
    {
        return GetItemQuantity(ItemType.MainCoin);
    }

    public List<(int ItemId, long Qunatity)> GetItemQuantities(ItemType itemType)
    {
        var items = new List<(int ItemId, long Qunatity)>();
        foreach (var (id, quantity) in _userDataInfo.ItemList)
        {
            if (!GameData.Instance.TryGetItemData(id, out var itemData)) continue;
            if (itemData.ItemType != itemType) continue;
            items.Add((id, quantity));
        }
        return items;
    }

    public bool HasEmptyInventorySlot(bool showToastMessage = true)
    {
        var usedSlotCount = 0;
        foreach (var (id, _) in _userDataInfo.ItemList)
        {
            if (!GameData.Instance.TryGetItemData(id, out var itemData)) continue;
            if (!GameData.Instance.ContainsInventoryTabData(itemData.ItemType)) continue;
            usedSlotCount++;
        }
        if (usedSlotCount < UnlockedInventorySlotCount) return true;

        LogManager.Log($"[UserInventory] HasEmptyInventorySlot: 인벤토리가 가득 참 (used={usedSlotCount}, unlocked={UnlockedInventorySlotCount})");
        if (showToastMessage)
        {
            // TODO(지선): 로컬라이제이션 키 추가 후 교체
            GlobalManager.Instance.ShowToastMessage("@인벤토리가 가득 참");
        }
        return false;
    }

    public void SortInventory()
    {
        _userDataInfo.ItemList.Sort((a, b) =>
        {
            var aItemData = GameData.Instance.GetItemData(a.ItemId);
            var bItemData = GameData.Instance.GetItemData(b.ItemId);
            var typeCompare = ((int)aItemData.ItemType).CompareTo((int)bItemData.ItemType);
            if (typeCompare != 0) return typeCompare;
            return aItemData.Order.CompareTo(bItemData.Order);
        });
    }

    #region Artifact

    public void SetEquippedArtifact(int itemId)
    {
        if (_userDataInfo.EquippedArtifactId == itemId) return;
        _userDataInfo.EquippedArtifactId = itemId;
        OnEquippedArtifactChanged?.Invoke();
    }

    public bool TrySetEquippedArtifact(ArtifactType artifactType)
    {
        var items = GetItemQuantities(ItemType.Artifact);
        foreach (var (id, quantity) in items)
        {
            if (quantity <= 0) continue;
            var data = GameData.Instance.GetArtifactData(id);
            if (data.ArtifactType != artifactType) continue;
            SetEquippedArtifact(id);
            return true;
        }
        return false;
    }

    #endregion

    #region QuickSlot

    public void SetQuickSlot(int slotIndex, int itemId)
    {
        if (slotIndex < 0 || slotIndex >= _userDataInfo.QuickSlotItemIds.Length) return;
        if (slotIndex >= _userDataInfo.UnlockedQuickSlotCount) return;

        if (!GameData.Instance.TryGetItemData(itemId, out var itemData)) return;
        if (itemData.ItemType == ItemType.Artifact) return;

        var prevItemId = _userDataInfo.QuickSlotItemIds[slotIndex];

        for (var i = 0; i < _userDataInfo.QuickSlotItemIds.Length; i++)
        {
            if (_userDataInfo.QuickSlotItemIds[i] != itemId) continue;
            _userDataInfo.QuickSlotItemIds[i] = prevItemId;
            break;
        }

        _userDataInfo.QuickSlotItemIds[slotIndex] = itemId;
        OnQuickSlotChanged?.Invoke();
    }

    public void ClearQuickSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= _userDataInfo.QuickSlotItemIds.Length) return;
        _userDataInfo.QuickSlotItemIds[slotIndex] = 0;
        OnQuickSlotChanged?.Invoke();
    }

    public int GetQuickSlotItemId(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= _userDataInfo.QuickSlotItemIds.Length) return 0;
        return _userDataInfo.QuickSlotItemIds[slotIndex];
    }

    #endregion

    #region ItemUse

    public IReadOnlyDictionary<int, int> DailyItemUseCounts => _userDataInfo.DailyItemUseCounts;

    public bool CanUseItemToday(int itemId, bool showToastMessage = true)
    {
        var dailyUseMaxCount = GameData.Instance.GetItemData(itemId).DailyUseMaxCount;
        if (dailyUseMaxCount <= 0) return true;

        var useCount = GetDailyItemUseCount(itemId);
        if (useCount < dailyUseMaxCount) return true;

        LogManager.Log($"[Item] CanUseItemToday: 하루 사용 횟수 초과 (itemId={itemId}, useCount={useCount}, max={dailyUseMaxCount})");
        if (showToastMessage)
        {
            // TODO(지선): 로컬라이제이션 키 추가 후 교체
            GlobalManager.Instance.ShowToastMessage("@오늘은 더 이상 사용할 수 없음");
        }
        return false;
    }

    public int GetDailyItemUseCount(int itemId)
    {
        return _userDataInfo.DailyItemUseCounts.GetValueOrDefault(itemId);
    }

    public void AddDailyItemUseCount(int itemId)
    {
        _userDataInfo.DailyItemUseCounts[itemId] = GetDailyItemUseCount(itemId) + 1;
    }

    private void ClearDailyItemUseCounts()
    {
        _userDataInfo.DailyItemUseCounts.Clear();
    }

    #endregion
}