using System.Collections.Generic;

public struct Localization
{
    public string Ko;
    public string En;
    public string Ja;
}

public partial class GameData
{
    private readonly Dictionary<string, Localization> _localizationDictionary = new();

    public Localization GetLocalization(string key) => _localizationDictionary[key];
    public bool TryGetLocalization(string key, out Localization value) => _localizationDictionary.TryGetValue(key, out value);

    private void LoadLocalization(SheetInfo sheetInfo)
    {
        foreach (var row in sheetInfo.Rows)
        {
            var key = (string)row[0];
            var localization = new Localization
            {
                Ko = (string)row[1],
                En = (string)row[2],
                Ja = (string)row[3],
            };
            _localizationDictionary[key] = localization;
        }
    }
}

public static class LocalizationKey
{
    public static readonly LocalKey GameTime_Am = new("GameTime.Am");
    public static readonly LocalKey GameTime_Pm = new("GameTime.Pm");
    public static readonly LocalKey Minigame_Slime_Score = new("Minigame.Slime.Score");
    public static readonly LocalKey FamiliarSelectPopup_BottomGuide = new("FamiliarSelectPopup.BottomGuide");
    public static readonly LocalKey SlimeMinigameResultPopup_NoRewardTitle = new("SlimeMinigameResultPopup.NoRewardTitle");
    public static readonly LocalKey SlimeMinigameResultPopup_Title = new("SlimeMinigameResultPopup.Title");
    public static readonly LocalKey SlimeMinigameResultPopup_Description = new("SlimeMinigameResultPopup.Description");
    public static readonly LocalKey SlimeMinigameResultPopup_NoRewardDescription = new("SlimeMinigameResultPopup.NoRewardDescription");
    public static readonly LocalKey MinigameResultPopup_Title = new("MinigameResultPopup.Title");
    public static readonly LocalKey MinigameResultPopup_NoRewardTitle = new("MinigameResultPopup.NoRewardTitle");
    public static readonly LocalKey PowderMinigameResultPopup_Description = new("PowderMinigameResultPopup.Description");
    public static readonly LocalKey PowderMinigameResultPopup_NoRewardDescription = new("PowderMinigameResultPopup.NoRewardDescription");
    public static readonly LocalKey MinigameResultPopup_RewardButton = new("MinigameResultPopup.RewardButton");
    public static readonly LocalKey MinigameResultPopup_NoRewardButton = new("MinigameResultPopup.NoRewardButton");
    public static readonly LocalKey ShopEndPopup_Description = new("ShopEndPopup.Description");
    public static readonly LocalKey ConfirmButton = new("ConfirmButton");
    public static readonly LocalKey CancelButton = new("CancelButton");
    public static readonly LocalKey ShopPopup_PurchasedAllTodayGuide = new("ShopPopup.PurchasedAllTodayGuide");
    public static readonly LocalKey ShopPopup_PurchasedAllGuide = new("ShopPopup.PurchasedAllGuide");
    public static readonly LocalKey ShopPopup_InsufficientPriceItem = new("ShopPopup.InsufficientPriceItem");
    public static readonly LocalKey ShoppingSquare_ClosedShop = new("ShoppingSquare.ClosedShop");
    public static readonly LocalKey ItemCount1 = new("ItemCount1");
    public static readonly LocalKey CottonCandyMinigameResultPopup_NoRewardDescription = new("CottonCandyMinigameResultPopup.NoRewardDescription");
    public static readonly LocalKey CottonCandyMinigameResultPopup_Description = new("CottonCandyMinigameResultPopup.Description");
    public static readonly LocalKey CottonCandyMinigame_Step1 = new("CottonCandyMinigame.Step1");
    public static readonly LocalKey CottonCandyMinigame_Step2 = new("CottonCandyMinigame.Step2");
    public static readonly LocalKey Familiar_ExcessCountWarning = new("Familiar.ExcessCountWarning");
    public static readonly LocalKey Familiar_DuplicationWarning = new("Familiar.DuplicationWarning");
    public static readonly LocalKey InventoryPopup_ItemCountZero = new("InventoryPopup.ItemCountZero");
    public static readonly LocalKey Familiar_CallMessage = new("Familiar.CallMessage");
    public static readonly LocalKey Familiar_SetIdleState = new("Familiar.SetIdleState");
    public static readonly LocalKey Familiar_SetSummonedState = new("Familiar.SetSummonedState");
    public static readonly LocalKey Familiar_EmptySlotMessage = new("Familiar.EmptySlotMessage");
    public static readonly LocalKey Familiar_EmptySlotNoFamiliarMessage = new("Familiar.EmptySlotNoFamiliarMessage");
    public static readonly LocalKey Familiar_LockedSlotMessage = new("Familiar.LockedSlotMessage");
    public static readonly LocalKey FamiliarSelectPopup_NotSelectMessage = new("FamiliarSelectPopup.NotSelectMessage");
    public static readonly LocalKey FamiliarSelectPopup_WorkingTimeMessage = new("FamiliarSelectPopup.WorkingTimeMessage");
    public static readonly LocalKey DayFormat = new("DayFormat");
    public static readonly LocalKey MinigameNotEnoughHpWarning = new("MinigameNotEnoughHpWarning");
    public static readonly LocalKey LibraryMinigameResultPopup_NoRewardTitle = new("LibraryMinigameResultPopup.NoRewardTitle");
    public static readonly LocalKey LibraryMinigameResultPopup_Title = new("LibraryMinigameResultPopup.Title");
    public static readonly LocalKey LibraryMinigameResultPopup_Description = new("LibraryMinigameResultPopup.Description");
    public static readonly LocalKey LibraryMinigameResultPopup_NoRewardDescription = new("LibraryMinigameResultPopup.NoRewardDescription");
    public static readonly LocalKey LibraryMinigameResultPopup_Score = new("LibraryMinigameResultPopup.Score");
    public static readonly LocalKey ToastMessage_NeedStick = new("ToastMessage.NeedStick");
    public static readonly LocalKey ToastMessage_NeedPowder = new("ToastMessage.NeedPowder");
    public static readonly LocalKey ToastMessage_NeedBubbleGun = new("ToastMessage.NeedBubbleGun");
    public static readonly LocalKey ToastMessage_NeedGrinder = new("ToastMessage.NeedGrinder");
    public static readonly LocalKey ToastMessage_NeedPendant = new("ToastMessage.NeedPendant");
}
