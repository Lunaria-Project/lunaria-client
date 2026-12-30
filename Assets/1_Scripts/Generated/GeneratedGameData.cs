using System.Collections.Generic;
using UnityEngine;

namespace Generated
{
    public partial class ArtifactCraftData
    {
        public int Id { get; private set; }
        public List<int> MaterialIds { get; private set; }
        public List<int> MaterialQuantities { get; private set; }
        public RequirementType RequirementType { get; private set; }
        public List<int> RequirementValues { get; private set; }
        public int Order { get; private set; }
        public int RequiredCoinQuantity { get; private set; }

        public static readonly ArtifactCraftData Invalid = new(default, new List<int>(), new List<int>(), default, new List<int>(), default, default);

        public ArtifactCraftData(int id, List<int> materialIds, List<int> materialQuantities, RequirementType requirementType, List<int> requirementValues, int order, int requiredCoinQuantity)
        {
            Id = id;
            MaterialIds = materialIds;
            MaterialQuantities = materialQuantities;
            RequirementType = requirementType;
            RequirementValues = requirementValues;
            Order = order;
            RequiredCoinQuantity = requiredCoinQuantity;
        }
    }

    public partial class CharacterInfoData
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string ResourceKey { get; private set; }

        public static readonly CharacterInfoData Invalid = new(default, string.Empty, string.Empty);

        public CharacterInfoData(int id, string name, string resourceKey)
        {
            Id = id;
            Name = name;
            ResourceKey = resourceKey;
        }
    }

    public partial class CutsceneData
    {
        public int CutsceneId { get; private set; }
        public int Order { get; private set; }
        public CutsceneCommand CutsceneCommand { get; private set; }
        public string CutsceneMessage { get; private set; }
        public List<int> IntValues { get; private set; }
        public List<string> StringValues { get; private set; }
        public Vector2 Position { get; private set; }

        public static readonly CutsceneData Invalid = new(default, default, default, string.Empty, new List<int>(), new List<string>(), default);

        public CutsceneData(int cutsceneId, int order, CutsceneCommand cutsceneCommand, string cutsceneMessage, List<int> intValues, List<string> stringValues, Vector2 position)
        {
            CutsceneId = cutsceneId;
            Order = order;
            CutsceneCommand = cutsceneCommand;
            CutsceneMessage = cutsceneMessage;
            IntValues = intValues;
            StringValues = stringValues;
            Position = position;
        }
    }

    public partial class CutsceneInfoData
    {
        public int CutsceneId { get; private set; }
        public string CutsceneName { get; private set; }
        public RequirementType TriggerRequirementType { get; private set; }
        public List<int> TriggerRequirementValues { get; private set; }
        public int Priority { get; private set; }
        public List<int> RewardIds { get; private set; }
        public List<int> RewardQuantities { get; private set; }
        public bool IsRepeatable { get; private set; }

        public static readonly CutsceneInfoData Invalid = new(default, string.Empty, default, new List<int>(), default, new List<int>(), new List<int>(), default);

        public CutsceneInfoData(int cutsceneId, string cutsceneName, RequirementType triggerRequirementType, List<int> triggerRequirementValues, int priority, List<int> rewardIds, List<int> rewardQuantities, bool isRepeatable)
        {
            CutsceneId = cutsceneId;
            CutsceneName = cutsceneName;
            TriggerRequirementType = triggerRequirementType;
            TriggerRequirementValues = triggerRequirementValues;
            Priority = priority;
            RewardIds = rewardIds;
            RewardQuantities = rewardQuantities;
            IsRepeatable = isRepeatable;
        }
    }

    public partial class CutsceneSelectionData
    {
        public int SelectionId { get; private set; }
        public RequirementType ShowRequirement { get; private set; }
        public List<int> ShowRequirementValues { get; private set; }
        public string SelectionTitle { get; private set; }
        public int SelectionCutsceneId { get; private set; }

        public static readonly CutsceneSelectionData Invalid = new(default, default, new List<int>(), string.Empty, default);

        public CutsceneSelectionData(int selectionId, RequirementType showRequirement, List<int> showRequirementValues, string selectionTitle, int selectionCutsceneId)
        {
            SelectionId = selectionId;
            ShowRequirement = showRequirement;
            ShowRequirementValues = showRequirementValues;
            SelectionTitle = selectionTitle;
            SelectionCutsceneId = selectionCutsceneId;
        }
    }

    public partial class EnumData
    {
        public string EnumName { get; private set; }
        public string Order { get; private set; }
        public string Value { get; private set; }
        public string DisplayName { get; private set; }
        public string ResourceKey { get; private set; }

        public static readonly EnumData Invalid = new(string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);

        public EnumData(string enumName, string order, string value, string displayName, string resourceKey)
        {
            EnumName = enumName;
            Order = order;
            Value = value;
            DisplayName = displayName;
            ResourceKey = resourceKey;
        }
    }

    public partial class GameSettingData
    {
        public string DataType { get; private set; }
        public string Name { get; private set; }
        public string Value { get; private set; }
        public string Design { get; private set; }

        public static readonly GameSettingData Invalid = new(string.Empty, string.Empty, string.Empty, string.Empty);

        public GameSettingData(string dataType, string name, string value, string design)
        {
            DataType = dataType;
            Name = name;
            Value = value;
            Design = design;
        }
    }

    public partial class LocalizationData
    {
        public string key { get; private set; }
        public string ko { get; private set; }
        public string en { get; private set; }
        public string ja { get; private set; }
        public bool UseInCode { get; private set; }

        public static readonly LocalizationData Invalid = new(string.Empty, string.Empty, string.Empty, string.Empty, default);

        public LocalizationData(string key, string ko, string en, string ja, bool useInCode)
        {
            key = key;
            ko = ko;
            en = en;
            ja = ja;
            UseInCode = useInCode;
        }
    }

    public partial class ArtifactData
    {
        public int Id { get; private set; }
        public ArtifactType ArtifactType { get; private set; }
        public string ResourceKey { get; private set; }

        public static readonly ArtifactData Invalid = new(default, default, string.Empty);

        public ArtifactData(int id, ArtifactType artifactType, string resourceKey)
        {
            Id = id;
            ArtifactType = artifactType;
            ResourceKey = resourceKey;
        }
    }

    public partial class FamiliarCallData
    {
        public int Id { get; private set; }
        public int FamiliarId { get; private set; }
        public string ResourceKey { get; private set; }
        public string Name { get; private set; }
        public int MaxHp { get; private set; }
        public bool IsTemporary { get; private set; }

        public static readonly FamiliarCallData Invalid = new(default, default, string.Empty, string.Empty, default, default);

        public FamiliarCallData(int id, int familiarId, string resourceKey, string name, int maxHp, bool isTemporary)
        {
            Id = id;
            FamiliarId = familiarId;
            ResourceKey = resourceKey;
            Name = name;
            MaxHp = maxHp;
            IsTemporary = isTemporary;
        }
    }

    public partial class InitialItemData
    {
        public int ItemId { get; private set; }
        public int Quantity { get; private set; }

        public static readonly InitialItemData Invalid = new(default, default);

        public InitialItemData(int itemId, int quantity)
        {
            ItemId = itemId;
            Quantity = quantity;
        }
    }

    public partial class InventoryTabData
    {
        public ItemType ItemType { get; private set; }
        public InventoryTabType InventoryTabType { get; private set; }

        public static readonly InventoryTabData Invalid = new(default, default);

        public InventoryTabData(ItemType itemType, InventoryTabType inventoryTabType)
        {
            ItemType = itemType;
            InventoryTabType = inventoryTabType;
        }
    }

    public partial class ItemData
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public string IconResourceKey { get; private set; }
        public ItemType ItemType { get; private set; }
        public int Order { get; private set; }
        public int ItemValue { get; private set; }
        public int DailyUseMaxCount { get; private set; }

        public static readonly ItemData Invalid = new(default, string.Empty, string.Empty, string.Empty, default, default, default, default);

        public ItemData(int id, string name, string description, string iconResourceKey, ItemType itemType, int order, int itemValue, int dailyUseMaxCount)
        {
            Id = id;
            Name = name;
            Description = description;
            IconResourceKey = iconResourceKey;
            ItemType = itemType;
            Order = order;
            ItemValue = itemValue;
            DailyUseMaxCount = dailyUseMaxCount;
        }
    }

    public partial class LoadingData
    {
        public int Id { get; private set; }
        public string Description { get; private set; }
        public string PrefabResourceKey { get; private set; }
        public string ResourceKey { get; private set; }
        public LoadingType LoadingType { get; private set; }

        public static readonly LoadingData Invalid = new(default, string.Empty, string.Empty, string.Empty, default);

        public LoadingData(int id, string description, string prefabResourceKey, string resourceKey, LoadingType loadingType)
        {
            Id = id;
            Description = description;
            PrefabResourceKey = prefabResourceKey;
            ResourceKey = resourceKey;
            LoadingType = loadingType;
        }
    }

    public partial class MapNpcInfoData
    {
        public int NpcId { get; private set; }
        public int CharacterId { get; private set; }
        public List<float> SpritePositionAndScale { get; private set; }
        public float ColliderRadius { get; private set; }
        public List<float> CompassUIPosition { get; private set; }

        public static readonly MapNpcInfoData Invalid = new(default, default, new List<float>(), default, new List<float>());

        public MapNpcInfoData(int npcId, int characterId, List<float> spritePositionAndScale, float colliderRadius, List<float> compassUIPosition)
        {
            NpcId = npcId;
            CharacterId = characterId;
            SpritePositionAndScale = spritePositionAndScale;
            ColliderRadius = colliderRadius;
            CompassUIPosition = compassUIPosition;
        }
    }

    public partial class MapNpcMenuData
    {
        public int NpcId { get; private set; }
        public string MenuName { get; private set; }
        public RequirementType ShowRequirement { get; private set; }
        public List<int> ShowRequirementValues { get; private set; }
        public int Order { get; private set; }
        public int Priority { get; private set; }
        public bool ShowMenuPopup { get; private set; }
        public NpcMenuFunctionType FunctionType { get; private set; }
        public int FunctionValue { get; private set; }

        public static readonly MapNpcMenuData Invalid = new(default, string.Empty, default, new List<int>(), default, default, default, default, default);

        public MapNpcMenuData(int npcId, string menuName, RequirementType showRequirement, List<int> showRequirementValues, int order, int priority, bool showMenuPopup, NpcMenuFunctionType functionType, int functionValue)
        {
            NpcId = npcId;
            MenuName = menuName;
            ShowRequirement = showRequirement;
            ShowRequirementValues = showRequirementValues;
            Order = order;
            Priority = priority;
            ShowMenuPopup = showMenuPopup;
            FunctionType = functionType;
            FunctionValue = functionValue;
        }
    }

    public partial class MapNpcPositionData
    {
        public int NpcId { get; private set; }
        public RequirementType ShowRequirement { get; private set; }
        public List<int> ShowRequirementValues { get; private set; }
        public MapType MapType { get; private set; }
        public List<float> Positions { get; private set; }

        public static readonly MapNpcPositionData Invalid = new(default, default, new List<int>(), default, new List<float>());

        public MapNpcPositionData(int npcId, RequirementType showRequirement, List<int> showRequirementValues, MapType mapType, List<float> positions)
        {
            NpcId = npcId;
            ShowRequirement = showRequirement;
            ShowRequirementValues = showRequirementValues;
            MapType = mapType;
            Positions = positions;
        }
    }

    public partial class MapStaticNpcMenuData
    {
        public int NpcId { get; private set; }
        public string MenuName { get; private set; }
        public RequirementType ShowRequirement { get; private set; }
        public List<int> ShowRequirementValues { get; private set; }
        public int Order { get; private set; }
        public int Priority { get; private set; }
        public NpcMenuFunctionType FunctionType { get; private set; }
        public int FunctionValue { get; private set; }

        public static readonly MapStaticNpcMenuData Invalid = new(default, string.Empty, default, new List<int>(), default, default, default, default);

        public MapStaticNpcMenuData(int npcId, string menuName, RequirementType showRequirement, List<int> showRequirementValues, int order, int priority, NpcMenuFunctionType functionType, int functionValue)
        {
            NpcId = npcId;
            MenuName = menuName;
            ShowRequirement = showRequirement;
            ShowRequirementValues = showRequirementValues;
            Order = order;
            Priority = priority;
            FunctionType = functionType;
            FunctionValue = functionValue;
        }
    }

    public partial class MinigameInfoData
    {
        public MinigameType MinigameType { get; private set; }
        public int DurationHours { get; private set; }
        public int FamiliarDurationHours { get; private set; }
        public int MinigameSeconds { get; private set; }
        public ArtifactType EquippedArtifactType { get; private set; }
        public string Title { get; private set; }
        public string Description { get; private set; }
        public List<int> FamiliarRewardIds { get; private set; }
        public List<int> FamiliarRewardQuantities { get; private set; }
        public int RequiredHp { get; private set; }

        public static readonly MinigameInfoData Invalid = new(default, default, default, default, default, string.Empty, string.Empty, new List<int>(), new List<int>(), default);

        public MinigameInfoData(MinigameType minigameType, int durationHours, int familiarDurationHours, int minigameSeconds, ArtifactType equippedArtifactType, string title, string description, List<int> familiarRewardIds, List<int> familiarRewardQuantities, int requiredHp)
        {
            MinigameType = minigameType;
            DurationHours = durationHours;
            FamiliarDurationHours = familiarDurationHours;
            MinigameSeconds = minigameSeconds;
            EquippedArtifactType = equippedArtifactType;
            Title = title;
            Description = description;
            FamiliarRewardIds = familiarRewardIds;
            FamiliarRewardQuantities = familiarRewardQuantities;
            RequiredHp = requiredHp;
        }
    }

    public partial class MinigameRewardData
    {
        public MinigameType MinigameType { get; private set; }
        public bool IsScoreValueRewardMultiplier { get; private set; }
        public int ScoreValue { get; private set; }
        public List<int> RewardIds { get; private set; }
        public List<int> RewardQuantities { get; private set; }

        public static readonly MinigameRewardData Invalid = new(default, default, default, new List<int>(), new List<int>());

        public MinigameRewardData(MinigameType minigameType, bool isScoreValueRewardMultiplier, int scoreValue, List<int> rewardIds, List<int> rewardQuantities)
        {
            MinigameType = minigameType;
            IsScoreValueRewardMultiplier = isScoreValueRewardMultiplier;
            ScoreValue = scoreValue;
            RewardIds = rewardIds;
            RewardQuantities = rewardQuantities;
        }
    }

    public partial class RequirementInfoData
    {
        public RequirementType RequirementType { get; private set; }

        public static readonly RequirementInfoData Invalid = new(default);

        public RequirementInfoData(RequirementType requirementType)
        {
            RequirementType = requirementType;
        }
    }

    public partial class ShopInfoData
    {
        public int ShopId { get; private set; }
        public int StartTime { get; private set; }
        public int EndTime { get; private set; }
        public ShopType ShopType { get; private set; }
        public MinigameType MinigameType { get; private set; }
        public string IconResourceKey { get; private set; }

        public static readonly ShopInfoData Invalid = new(default, default, default, default, default, string.Empty);

        public ShopInfoData(int shopId, int startTime, int endTime, ShopType shopType, MinigameType minigameType, string iconResourceKey)
        {
            ShopId = shopId;
            StartTime = startTime;
            EndTime = endTime;
            ShopType = shopType;
            MinigameType = minigameType;
            IconResourceKey = iconResourceKey;
        }
    }

    public partial class ShopProductData
    {
        public int ShopId { get; private set; }
        public int ProductId { get; private set; }
        public int ProductItemId { get; private set; }
        public int RefreshAmount { get; private set; }
        public int MaxPurchasableQuantity { get; private set; }
        public RequirementType SaleRequirementType { get; private set; }
        public List<int> SaleRequirementValues { get; private set; }
        public int PriceItemId { get; private set; }
        public int PriceQuantity { get; private set; }

        public static readonly ShopProductData Invalid = new(default, default, default, default, default, default, new List<int>(), default, default);

        public ShopProductData(int shopId, int productId, int productItemId, int refreshAmount, int maxPurchasableQuantity, RequirementType saleRequirementType, List<int> saleRequirementValues, int priceItemId, int priceQuantity)
        {
            ShopId = shopId;
            ProductId = productId;
            ProductItemId = productItemId;
            RefreshAmount = refreshAmount;
            MaxPurchasableQuantity = maxPurchasableQuantity;
            SaleRequirementType = saleRequirementType;
            SaleRequirementValues = saleRequirementValues;
            PriceItemId = priceItemId;
            PriceQuantity = priceQuantity;
        }
    }

    public partial class SpaceFishingItemData
    {
        public int ProductItemId { get; private set; }
        public float Weight { get; private set; }
        public float TimingGaugeMin { get; private set; }
        public float TimingGaugeMax { get; private set; }
        public float ReelingSpeedRatio { get; private set; }
        public int CountMin { get; private set; }
        public int CountMax { get; private set; }
        public float ShadowSize { get; private set; }

        public static readonly SpaceFishingItemData Invalid = new(default, default, default, default, default, default, default, default);

        public SpaceFishingItemData(int productItemId, float weight, float timingGaugeMin, float timingGaugeMax, float reelingSpeedRatio, int countMin, int countMax, float shadowSize)
        {
            ProductItemId = productItemId;
            Weight = weight;
            TimingGaugeMin = timingGaugeMin;
            TimingGaugeMax = timingGaugeMax;
            ReelingSpeedRatio = reelingSpeedRatio;
            CountMin = countMin;
            CountMax = countMax;
            ShadowSize = shadowSize;
        }
    }
}
