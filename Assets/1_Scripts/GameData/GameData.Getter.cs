using System.Collections.Generic;
using Generated;
using JetBrains.Annotations;
using UnityEngine;

public partial class GameData
{
    public List<CutsceneData> GetCutsceneDataListById(int cutsceneId)
    {
        var result = new List<CutsceneData>();
        foreach (var data in DTCutsceneData)
        {
            if (data.CutsceneId != cutsceneId) continue;
            result.Add(data);
        }

        result.Sort((left, right) => left.Order.CompareTo(right.Order));
        return result;
    }

    public List<MapNpcMenuData> GetActivatedMapNpcMenuDataListByNpcId(int npcDataId)
    {
        var result = new List<MapNpcMenuData>();
        foreach (var data in _dtMapNpcMenuData)
        {
            if (data.NpcId != npcDataId) continue;
            if (!RequirementManager.Instance.IsSatisfied(data.ShowRequirement, data.ShowRequirementValues)) continue;

            result.Add(data);
        }

        result.Sort((left, right) => left.Order.CompareTo(right.Order));
        return result;
    }

    [CanBeNull]
    public MapNpcMenuData GetNpcMenuData(int npcDataId)
    {
        var menuDataList = GetActivatedMapNpcMenuDataListByNpcId(npcDataId);
        var priority = int.MinValue;
        MapNpcMenuData outData = default;
        foreach (var data in menuDataList)
        {
            if (priority >= data.Priority) continue;
            priority = data.Priority;
            outData = data;
        }
        return outData;
    }

    [CanBeNull]
    public MapStaticNpcMenuData GetStaticNpcMenuData(int npcDataId)
    {
        foreach (var data in _dtMapStaticNpcMenuData)
        {
            if (data.NpcId != npcDataId) continue;
            if (!RequirementManager.Instance.IsSatisfied(data.ShowRequirement, data.ShowRequirementValues)) continue;
            return data;
        }
        return null;
    }

    public List<LoadingData> GetLoadingDataByLoadingType(LoadingType type)
    {
        var result = new List<LoadingData>();
        foreach (var (_, data) in _dtLoadingData)
        {
            if (data.LoadingType != type) continue;
            result.Add(data);
        }
        return result;
    }

    public ShopInfoData GetShopInfoDataByShopType(ShopType shopType)
    {
        foreach (var (_, data) in _dtShopInfoData)
        {
            if (data.ShopType != shopType) continue;
            return data;
        }
        LogManager.LogError($"GameData: ShopInfoData not found for {shopType}");
        return null;
    }

    public bool TryGetShopInfoDataByMinigameType(MinigameType minigameType, out ShopInfoData result)
    {
        foreach (var (_, data) in _dtShopInfoData)
        {
            if (data.MinigameType != minigameType) continue;
            result = data;
            return true;
        }
        result = null;
        return false;
    }

    public List<ShopProductData> GetShopProductDataListByShopType(ShopType shopType)
    {
        var result = new List<ShopProductData>();
        var shopId = GetShopInfoDataByShopType(shopType).ShopId;
        foreach (var (_, data) in _dtShopProductData)
        {
            if (data.ShopId != shopId) continue;
            result.Add(data);
        }
        return result;
    }

    public List<FamiliarCallData> GetFamiliarCallDataListByItemId(int familiarCallItemId)
    {
        var result = new List<FamiliarCallData>();
        foreach (var (_, data) in _dtFamiliarCallData)
        {
            if (data.Id != familiarCallItemId) continue;
            result.Add(data);
        }
        return result;
    }

    public bool TryGetMinigameRewards(MinigameType minigameType, int score, List<(int Id, long Quantity)> result)
    {
        result.Clear();

        MinigameRewardData rewardData = null;
        foreach (var data in _dtMinigameRewardData)
        {
            if (data.MinigameType != minigameType) continue;
            if (score < data.ScoreValue) continue;
            if (rewardData != null && data.ScoreValue < rewardData.ScoreValue) continue;
            rewardData = data;
        }
        if (rewardData == null) return false;

        var multiplier = rewardData.IsScoreValueRewardMultiplier ? score / rewardData.ScoreValue : 1;
        var rewardCount = Mathf.Min(rewardData.RewardIds.Count, rewardData.RewardQuantities.Count);
        for (var i = 0; i < rewardCount; i++)
        {
            result.Add((rewardData.RewardIds.GetAt(i), (long)rewardData.RewardQuantities.GetAt(i) * multiplier));
        }
        return result.Count > 0;
    }

    public SpaceFishingItemData GetRandomSpaceFishingItemData()
    {
        var totalWeight = 0f;
        foreach (var (_, data) in _dtSpaceFishingItemData)
        {
            totalWeight += data.Weight;
        }

        var result = SpaceFishingItemData.Invalid;
        var remainingWeight = UnityEngine.Random.Range(0f, totalWeight);
        foreach (var (_, data) in _dtSpaceFishingItemData)
        {
            if (data.Weight <= 0f) continue;

            result = data;
            remainingWeight -= data.Weight;
            if (remainingWeight <= 0f) break;
        }
        return result;
    }
}
