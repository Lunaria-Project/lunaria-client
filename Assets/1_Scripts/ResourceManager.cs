using Spine.Unity;
using UnityEngine;

public class ResourceManager : Singleton<ResourceManager>
{
    public Sprite LoadSprite(string resourceKey)
    {
        return AssetBundleManager.Instance.TryLoadAsset<Sprite>(resourceKey, out var sprite) ? sprite : null;
    }

    public TPrefab LoadPrefab<TPrefab>(string resourceKey) where TPrefab : MonoBehaviour
    {
        return AssetBundleManager.Instance.TryLoadAsset<TPrefab>(resourceKey, out var prefab) ? prefab : Resources.Load<TPrefab>(resourceKey);
    }

    public TData LoadScriptableObject<TData>(string resourceKey) where TData : ScriptableObject
    {
        return AssetBundleManager.Instance.TryLoadAsset<TData>(resourceKey, out var data) ? data : Resources.Load<TData>(resourceKey);
    }

    public GameObject LoadTitlePrefab()
    {
        return AssetBundleManager.Instance.TryLoadAsset<GameObject>("title", out var prefab) ? prefab : null;
    }

    public PopupBase LoadPopupPrefab(string resourceKey)
    {
        return LoadPrefab<PopupBase>(resourceKey);
    }

    public LoadingObject LoadLoadingObject(string resourceKey)
    {
        return LoadPrefab<LoadingObject>(resourceKey);
    }

    public MapConfig LoadMapConfig()
    {
        return LoadScriptableObject<MapConfig>("map_config");
    }

    public SkeletonDataAsset LoadCharacterSkeletonData(string resourceKey)
    {
        var skeletonDataResourceKey = $"{resourceKey}_skeletondata";
        return LoadScriptableObject<SkeletonDataAsset>(skeletonDataResourceKey);
    }

    public Sprite LoadCutsceneCharacterSprite(string resourceKey)
    {
        var cutsceneResourceKey = $"{resourceKey}_cutscene";
        return LoadSprite(cutsceneResourceKey);
    }

    public Sprite LoadFamiliarSprite(string resourceKey, bool isFront, int frameNumber)
    {
        var direction = isFront ? "front" : "back";
        return LoadSprite($"{resourceKey}_{direction}{frameNumber:D2}");
    }

    public Sprite LoadSlimeMinigameSprite(SlimeType type, bool isAttack = false)
    {
        var resourceKey = type switch
        {
            SlimeType.Level1      => "slime_01",
            SlimeType.Level2      => "slime_02",
            SlimeType.Level3      => "slime_03",
            SlimeType.ToxicLevel1 => "toxic_slime_01",
            SlimeType.ToxicLevel2 => "toxic_slime_02",
            SlimeType.ToxicLevel3 => "toxic_slime_03",
            _                     => null,
        };
        return LoadSprite(isAttack ? $"{resourceKey}_attack" : resourceKey);
    }

    public Sprite LoadCottonCandyMinigameSprite(int layerIndex, CottonCandyColor color, CottonCandyShape shape)
    {
        var colorName = color.ToString().ToLowerInvariant();
        if (layerIndex < 2)
        {
            shape = CottonCandyShape.Circle;
        }
        var resourceKey = shape switch
        {
            CottonCandyShape.Circle => $"ui_cotton_{GetCottonCandyLayerOrdinal(layerIndex)}_{colorName}",
            CottonCandyShape.Cat    => $"ui_cotton_cat_{colorName}",
            CottonCandyShape.Star   => $"ui_cotton_star_{colorName}",
            _                       => null,
        };
        return LoadSprite(resourceKey);
    }

    private static string GetCottonCandyLayerOrdinal(int layerIndex)
    {
        return layerIndex switch
        {
            0 => "1st",
            1 => "2nd",
            2 => "3rd",
            _ => null,
        };
    }

    public NormalMap LoadMap(MapType type)
    {
        var resourceKey = type switch
        {
            MapType.Myhome          => "myhome_map",
            MapType.ShoppingSquare  => "shopping_square_map",
            MapType.PowderShop      => "powder_shop_map",
            MapType.CottonCandyShop => "cotton_candy_shop_map",
            MapType.BlanketShop     => "blanket_shop_map",
            MapType.Library         => "library_map",
            _                       => string.Empty,
        };
        if (string.IsNullOrEmpty(resourceKey)) return null;
        return LoadPrefab<NormalMap>(resourceKey);
    }
    
    public PlayerObject LoadPlayerObject()
    {
        return LoadPrefab<PlayerObject>("map_player");
    }
    
    public NpcObject LoadNpcObject()
    {
        return LoadPrefab<NpcObject>("map_npc");
    }
}