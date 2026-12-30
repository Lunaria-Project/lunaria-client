using System.Collections.Generic;
using Generated;

public partial class GameData
{
    // ArtifactCraftData - ArtifactCraftData, key: Id
    public IReadOnlyDictionary<int, ArtifactCraftData> DTArtifactCraftData => _dtArtifactCraftData;
    public bool TryGetArtifactCraftData(int key, out ArtifactCraftData result) => DTArtifactCraftData.TryGetValue(key, out result);
    public ArtifactCraftData GetArtifactCraftData(int key)
    {
        if (DTArtifactCraftData.TryGetValue(key, out var result)) return result;
        LogManager.LogErrorPack("[GameData] ArtifactCraftData: key를 찾을 수 없습니다.", key);
        return ArtifactCraftData.Invalid;
    }
    public bool ContainsArtifactCraftData(int key) => DTArtifactCraftData.ContainsKey(key);
    private readonly Dictionary<int, ArtifactCraftData> _dtArtifactCraftData = new();

    // CharacterInfoData - CharacterInfoData, key: Id
    public IReadOnlyDictionary<int, CharacterInfoData> DTCharacterInfoData => _dtCharacterInfoData;
    public bool TryGetCharacterInfoData(int key, out CharacterInfoData result) => DTCharacterInfoData.TryGetValue(key, out result);
    public CharacterInfoData GetCharacterInfoData(int key)
    {
        if (DTCharacterInfoData.TryGetValue(key, out var result)) return result;
        LogManager.LogErrorPack("[GameData] CharacterInfoData: key를 찾을 수 없습니다.", key);
        return CharacterInfoData.Invalid;
    }
    public bool ContainsCharacterInfoData(int key) => DTCharacterInfoData.ContainsKey(key);
    private readonly Dictionary<int, CharacterInfoData> _dtCharacterInfoData = new();

    // CutsceneData - CutsceneData
    public IReadOnlyList<CutsceneData> DTCutsceneData => _dtCutsceneData;
    private List<CutsceneData> _dtCutsceneData = new();

    // CutsceneInfoData - CutsceneInfoData, key: CutsceneId
    public IReadOnlyDictionary<int, CutsceneInfoData> DTCutsceneInfoData => _dtCutsceneInfoData;
    public bool TryGetCutsceneInfoData(int key, out CutsceneInfoData result) => DTCutsceneInfoData.TryGetValue(key, out result);
    public CutsceneInfoData GetCutsceneInfoData(int key)
    {
        if (DTCutsceneInfoData.TryGetValue(key, out var result)) return result;
        LogManager.LogErrorPack("[GameData] CutsceneInfoData: key를 찾을 수 없습니다.", key);
        return CutsceneInfoData.Invalid;
    }
    public bool ContainsCutsceneInfoData(int key) => DTCutsceneInfoData.ContainsKey(key);
    private readonly Dictionary<int, CutsceneInfoData> _dtCutsceneInfoData = new();

    // CutsceneSelectionData - CutsceneSelectionData, key: SelectionId
    public IReadOnlyDictionary<int, CutsceneSelectionData> DTCutsceneSelectionData => _dtCutsceneSelectionData;
    public bool TryGetCutsceneSelectionData(int key, out CutsceneSelectionData result) => DTCutsceneSelectionData.TryGetValue(key, out result);
    public CutsceneSelectionData GetCutsceneSelectionData(int key)
    {
        if (DTCutsceneSelectionData.TryGetValue(key, out var result)) return result;
        LogManager.LogErrorPack("[GameData] CutsceneSelectionData: key를 찾을 수 없습니다.", key);
        return CutsceneSelectionData.Invalid;
    }
    public bool ContainsCutsceneSelectionData(int key) => DTCutsceneSelectionData.ContainsKey(key);
    private readonly Dictionary<int, CutsceneSelectionData> _dtCutsceneSelectionData = new();

    // EnumData - EnumData
    public IReadOnlyList<EnumData> DTEnumData => _dtEnumData;
    private List<EnumData> _dtEnumData = new();

    // GameSettingData - GameSettingData
    public IReadOnlyList<GameSettingData> DTGameSettingData => _dtGameSettingData;
    private List<GameSettingData> _dtGameSettingData = new();

    // LocalizationData - LocalizationData
    public IReadOnlyList<LocalizationData> DTLocalizationData => _dtLocalizationData;
    private List<LocalizationData> _dtLocalizationData = new();

    // ArtifactData - ArtifactData, key: Id
    public IReadOnlyDictionary<int, ArtifactData> DTArtifactData => _dtArtifactData;
    public bool TryGetArtifactData(int key, out ArtifactData result) => DTArtifactData.TryGetValue(key, out result);
    public ArtifactData GetArtifactData(int key)
    {
        if (DTArtifactData.TryGetValue(key, out var result)) return result;
        LogManager.LogErrorPack("[GameData] ArtifactData: key를 찾을 수 없습니다.", key);
        return ArtifactData.Invalid;
    }
    public bool ContainsArtifactData(int key) => DTArtifactData.ContainsKey(key);
    private readonly Dictionary<int, ArtifactData> _dtArtifactData = new();

    // FamiliarCallData - FamiliarCallData, key: FamiliarId
    public IReadOnlyDictionary<int, FamiliarCallData> DTFamiliarCallData => _dtFamiliarCallData;
    public bool TryGetFamiliarCallData(int key, out FamiliarCallData result) => DTFamiliarCallData.TryGetValue(key, out result);
    public FamiliarCallData GetFamiliarCallData(int key)
    {
        if (DTFamiliarCallData.TryGetValue(key, out var result)) return result;
        LogManager.LogErrorPack("[GameData] FamiliarCallData: key를 찾을 수 없습니다.", key);
        return FamiliarCallData.Invalid;
    }
    public bool ContainsFamiliarCallData(int key) => DTFamiliarCallData.ContainsKey(key);
    private readonly Dictionary<int, FamiliarCallData> _dtFamiliarCallData = new();

    // InitialItemData - InitialItemData, key: ItemId
    public IReadOnlyDictionary<int, InitialItemData> DTInitialItemData => _dtInitialItemData;
    public bool TryGetInitialItemData(int key, out InitialItemData result) => DTInitialItemData.TryGetValue(key, out result);
    public InitialItemData GetInitialItemData(int key)
    {
        if (DTInitialItemData.TryGetValue(key, out var result)) return result;
        LogManager.LogErrorPack("[GameData] InitialItemData: key를 찾을 수 없습니다.", key);
        return InitialItemData.Invalid;
    }
    public bool ContainsInitialItemData(int key) => DTInitialItemData.ContainsKey(key);
    private readonly Dictionary<int, InitialItemData> _dtInitialItemData = new();

    // InventoryTabData - InventoryTabData, key: ItemType
    public IReadOnlyDictionary<ItemType, InventoryTabData> DTInventoryTabData => _dtInventoryTabData;
    public bool TryGetInventoryTabData(ItemType key, out InventoryTabData result) => DTInventoryTabData.TryGetValue(key, out result);
    public InventoryTabData GetInventoryTabData(ItemType key)
    {
        if (DTInventoryTabData.TryGetValue(key, out var result)) return result;
        LogManager.LogErrorPack("[GameData] InventoryTabData: key를 찾을 수 없습니다.", key);
        return InventoryTabData.Invalid;
    }
    public bool ContainsInventoryTabData(ItemType key) => DTInventoryTabData.ContainsKey(key);
    private readonly Dictionary<ItemType, InventoryTabData> _dtInventoryTabData = new();

    // ItemData - ItemData, key: Id
    public IReadOnlyDictionary<int, ItemData> DTItemData => _dtItemData;
    public bool TryGetItemData(int key, out ItemData result) => DTItemData.TryGetValue(key, out result);
    public ItemData GetItemData(int key)
    {
        if (DTItemData.TryGetValue(key, out var result)) return result;
        LogManager.LogErrorPack("[GameData] ItemData: key를 찾을 수 없습니다.", key);
        return ItemData.Invalid;
    }
    public bool ContainsItemData(int key) => DTItemData.ContainsKey(key);
    private readonly Dictionary<int, ItemData> _dtItemData = new();

    // LoadingData - LoadingData, key: Id
    public IReadOnlyDictionary<int, LoadingData> DTLoadingData => _dtLoadingData;
    public bool TryGetLoadingData(int key, out LoadingData result) => DTLoadingData.TryGetValue(key, out result);
    public LoadingData GetLoadingData(int key)
    {
        if (DTLoadingData.TryGetValue(key, out var result)) return result;
        LogManager.LogErrorPack("[GameData] LoadingData: key를 찾을 수 없습니다.", key);
        return LoadingData.Invalid;
    }
    public bool ContainsLoadingData(int key) => DTLoadingData.ContainsKey(key);
    private readonly Dictionary<int, LoadingData> _dtLoadingData = new();

    // MapNpcInfoData - MapNpcInfoData, key: NpcId
    public IReadOnlyDictionary<int, MapNpcInfoData> DTMapNpcInfoData => _dtMapNpcInfoData;
    public bool TryGetMapNpcInfoData(int key, out MapNpcInfoData result) => DTMapNpcInfoData.TryGetValue(key, out result);
    public MapNpcInfoData GetMapNpcInfoData(int key)
    {
        if (DTMapNpcInfoData.TryGetValue(key, out var result)) return result;
        LogManager.LogErrorPack("[GameData] MapNpcInfoData: key를 찾을 수 없습니다.", key);
        return MapNpcInfoData.Invalid;
    }
    public bool ContainsMapNpcInfoData(int key) => DTMapNpcInfoData.ContainsKey(key);
    private readonly Dictionary<int, MapNpcInfoData> _dtMapNpcInfoData = new();

    // MapNpcMenuData - MapNpcMenuData
    public IReadOnlyList<MapNpcMenuData> DTMapNpcMenuData => _dtMapNpcMenuData;
    private List<MapNpcMenuData> _dtMapNpcMenuData = new();

    // MapNpcPositionData - MapNpcPositionData
    public IReadOnlyList<MapNpcPositionData> DTMapNpcPositionData => _dtMapNpcPositionData;
    private List<MapNpcPositionData> _dtMapNpcPositionData = new();

    // MapStaticNpcMenuData - MapStaticNpcMenuData
    public IReadOnlyList<MapStaticNpcMenuData> DTMapStaticNpcMenuData => _dtMapStaticNpcMenuData;
    private List<MapStaticNpcMenuData> _dtMapStaticNpcMenuData = new();

    // MinigameInfoData - MinigameInfoData, key: MinigameType
    public IReadOnlyDictionary<MinigameType, MinigameInfoData> DTMinigameInfoData => _dtMinigameInfoData;
    public bool TryGetMinigameInfoData(MinigameType key, out MinigameInfoData result) => DTMinigameInfoData.TryGetValue(key, out result);
    public MinigameInfoData GetMinigameInfoData(MinigameType key)
    {
        if (DTMinigameInfoData.TryGetValue(key, out var result)) return result;
        LogManager.LogErrorPack("[GameData] MinigameInfoData: key를 찾을 수 없습니다.", key);
        return MinigameInfoData.Invalid;
    }
    public bool ContainsMinigameInfoData(MinigameType key) => DTMinigameInfoData.ContainsKey(key);
    private readonly Dictionary<MinigameType, MinigameInfoData> _dtMinigameInfoData = new();

    // MinigameRewardData - MinigameRewardData
    public IReadOnlyList<MinigameRewardData> DTMinigameRewardData => _dtMinigameRewardData;
    private List<MinigameRewardData> _dtMinigameRewardData = new();

    // RequirementInfoData - RequirementInfoData, key: RequirementType
    public IReadOnlyDictionary<RequirementType, RequirementInfoData> DTRequirementInfoData => _dtRequirementInfoData;
    public bool TryGetRequirementInfoData(RequirementType key, out RequirementInfoData result) => DTRequirementInfoData.TryGetValue(key, out result);
    public RequirementInfoData GetRequirementInfoData(RequirementType key)
    {
        if (DTRequirementInfoData.TryGetValue(key, out var result)) return result;
        LogManager.LogErrorPack("[GameData] RequirementInfoData: key를 찾을 수 없습니다.", key);
        return RequirementInfoData.Invalid;
    }
    public bool ContainsRequirementInfoData(RequirementType key) => DTRequirementInfoData.ContainsKey(key);
    private readonly Dictionary<RequirementType, RequirementInfoData> _dtRequirementInfoData = new();

    // ShopInfoData - ShopInfoData, key: ShopId
    public IReadOnlyDictionary<int, ShopInfoData> DTShopInfoData => _dtShopInfoData;
    public bool TryGetShopInfoData(int key, out ShopInfoData result) => DTShopInfoData.TryGetValue(key, out result);
    public ShopInfoData GetShopInfoData(int key)
    {
        if (DTShopInfoData.TryGetValue(key, out var result)) return result;
        LogManager.LogErrorPack("[GameData] ShopInfoData: key를 찾을 수 없습니다.", key);
        return ShopInfoData.Invalid;
    }
    public bool ContainsShopInfoData(int key) => DTShopInfoData.ContainsKey(key);
    private readonly Dictionary<int, ShopInfoData> _dtShopInfoData = new();

    // ShopProductData - ShopProductData, key: ProductId
    public IReadOnlyDictionary<int, ShopProductData> DTShopProductData => _dtShopProductData;
    public bool TryGetShopProductData(int key, out ShopProductData result) => DTShopProductData.TryGetValue(key, out result);
    public ShopProductData GetShopProductData(int key)
    {
        if (DTShopProductData.TryGetValue(key, out var result)) return result;
        LogManager.LogErrorPack("[GameData] ShopProductData: key를 찾을 수 없습니다.", key);
        return ShopProductData.Invalid;
    }
    public bool ContainsShopProductData(int key) => DTShopProductData.ContainsKey(key);
    private readonly Dictionary<int, ShopProductData> _dtShopProductData = new();

    // SpaceFishingItemData - SpaceFishingItemData, key: ProductItemId
    public IReadOnlyDictionary<int, SpaceFishingItemData> DTSpaceFishingItemData => _dtSpaceFishingItemData;
    public bool TryGetSpaceFishingItemData(int key, out SpaceFishingItemData result) => DTSpaceFishingItemData.TryGetValue(key, out result);
    public SpaceFishingItemData GetSpaceFishingItemData(int key)
    {
        if (DTSpaceFishingItemData.TryGetValue(key, out var result)) return result;
        LogManager.LogErrorPack("[GameData] SpaceFishingItemData: key를 찾을 수 없습니다.", key);
        return SpaceFishingItemData.Invalid;
    }
    public bool ContainsSpaceFishingItemData(int key) => DTSpaceFishingItemData.ContainsKey(key);
    private readonly Dictionary<int, SpaceFishingItemData> _dtSpaceFishingItemData = new();
}
