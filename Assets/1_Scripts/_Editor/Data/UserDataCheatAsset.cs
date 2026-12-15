using System;
using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(menuName = "Lunaria/user_data_cheat_asset")]
public class UserDataCheatAsset : ScriptableObject
{
    [Serializable]
    public class SerializedUserData : SerializedDictionary<ItemDataId, long> { }
    
    [Serializable]
    public struct ItemDataId
    {
#if UNITY_EDITOR
        [ValueDropdown("@DataIdDropDownList.GetItemDataIds()")]
#endif
        public int DataId;
    }

    [Serializable]
    public struct SummonedFamiliar
    {
#if UNITY_EDITOR
        [ValueDropdown("@DataIdDropDownList.GetFamiliarCallDataIds()")]
#endif
        public int DataId;
        [InfoBox("0 이하면 최대 HP로 시작")]
        public int Hp;
    }

    [SerializeField] private SerializedUserData _userInventory = new();
    [SerializeField] private SummonedFamiliar[] _summonedFamiliars = Array.Empty<SummonedFamiliar>();
    [SerializeField] private float _initSlimeGauge;
    [SerializeField] private int _timeSpeedMultiplier;
    [SerializeField] private int _initMaxUserHp;
    [SerializeField] private int _initUserHp = -1;

    public SerializedUserData UserInventory => _userInventory;
    public SummonedFamiliar[] SummonedFamiliars => _summonedFamiliars;
    public float InitSlimeGauge => _initSlimeGauge;
    public int InitMaxUserHp => _initMaxUserHp;
    public int InitUserHp => _initUserHp;
    public int TimeSpeedMultiplier => _timeSpeedMultiplier;
}