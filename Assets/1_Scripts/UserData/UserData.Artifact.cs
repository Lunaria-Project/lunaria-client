public partial class UserData // Artifact
{
    public bool CreateArtifact(int craftId)
    {
        var craftData = GameData.Instance.GetArtifactCraftData(craftId);
        var mainCoinCount = GetMainCoinCount();
        if (mainCoinCount < craftData.RequiredCoinQuantity)
        {
            LogManager.LogError($"[UserData] CreateArtifact: 메인 코인이 부족합니다. craftId({craftId}), required({craftData.RequiredCoinQuantity}), current({mainCoinCount})");
            return false;
        }

        RemoveMainCoin(craftData.RequiredCoinQuantity);
        AddReward(craftData.Id, 1);
        return true;
    }
}
