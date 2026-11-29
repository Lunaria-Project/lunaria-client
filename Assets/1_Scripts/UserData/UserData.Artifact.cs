using System;

public partial class UserData // Artifact
{
    public event Action<int> OnArtifactCreated;

    public bool CreateArtifact(int craftId)
    {
        var craftData = GameData.Instance.GetArtifactCraftData(craftId);
        var mainCoinCount = GetMainCoinCount();
        if (mainCoinCount < craftData.RequiredCoinQuantity)
        {
            LogManager.LogError($"[UserData] CreateArtifact: 메인 코인이 부족합니다. craftId({craftId}), required({craftData.RequiredCoinQuantity}), current({mainCoinCount})");
            return false;
        }

        for (var i = 0; i < craftData.MaterialIds.Count; i++)
        {
            var materialId = craftData.MaterialIds.GetAt(i);
            var requiredQuantity = craftData.MaterialQuantities.GetAt(i);
            var materialQuantity = GetItemQuantity(materialId);
            if (materialQuantity >= requiredQuantity) continue;

            LogManager.LogError($"[UserData] CreateArtifact: 재료가 부족합니다. craftId({craftId}), materialId({materialId}), required({requiredQuantity}), current({materialQuantity})");
            return false;
        }

        RemoveMainCoin(craftData.RequiredCoinQuantity);
        for (var i = 0; i < craftData.MaterialIds.Count; i++)
        {
            RemoveItem(craftData.MaterialIds.GetAt(i), craftData.MaterialQuantities.GetAt(i));
        }
        AddReward(craftData.Id, 1);
        OnArtifactCreated?.Invoke(craftId);
        return true;
    }
}
