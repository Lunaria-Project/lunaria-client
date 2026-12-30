using System.Collections.Generic;

public partial class PopupManager
{
    public enum Type
    {
        None = 0,
        NpcSelection = 1,
        CountDown = 2,
        Shortcut = 3,
        SlimeMinigameInfo = 4,
        SlimeMinigameReady = 5,
        SlimeMinigameResult = 6,
        PowderPortalMinigameInfo = 7,
        PowderPortalMinigameReady = 8,
        PowderPortalMinigameResult = 9,
        SystemButton = 10,
        Inventory = 11,
        PowderShop = 12,
        CottonCandyMinigameInfo = 13,
        CottonCandyMinigameReady = 14,
        CottonCandyMinigameResult = 15,
        MinigameFamiliarSelect = 16,
        DailyReceipt = 17,
        LibraryMinigameInfo = 18,
        LibraryMinigameReady = 19,
        LibraryMinigameResult = 20,
        ArtifactCraftConfirm = 21,
        ArtifactCraftPayment = 22,
        ArtifactCraft = 23,
        ArtifactCraftResult = 24,
        SpaceFishingResult = 25,
    }

    private readonly Dictionary<Type, string> _popupResourceKey = new()
    {
        { Type.NpcSelection, "npc_selection_popup" },
        { Type.CountDown, "count_down_popup" },
        { Type.Shortcut, "shortcut_popup" },
        { Type.SlimeMinigameInfo, "slime_minigame_info_popup" },
        { Type.SlimeMinigameReady, "slime_minigame_ready_popup" },
        { Type.SlimeMinigameResult, "slime_minigame_result_popup" },
        { Type.PowderPortalMinigameInfo, "powder_portal_minigame_info_popup" },
        { Type.PowderPortalMinigameReady, "powder_portal_minigame_ready_popup" },
        { Type.PowderPortalMinigameResult, "powder_portal_minigame_result_popup" },
        { Type.SystemButton, "system_button_popup" },
        { Type.Inventory, "inventory_popup" },
        { Type.PowderShop, "powder_shop_popup" },
        { Type.CottonCandyMinigameInfo, "cotton_candy_minigame_info_popup" },
        { Type.CottonCandyMinigameReady, "cotton_candy_minigame_ready_popup" },
        { Type.CottonCandyMinigameResult, "cotton_candy_minigame_result_popup" },
        { Type.MinigameFamiliarSelect, "minigame_familiar_select_popup" },
        { Type.DailyReceipt, "daily_receipt_popup" },
        { Type.LibraryMinigameInfo, "library_minigame_info_popup" },
        { Type.LibraryMinigameReady, "library_minigame_ready_popup" },
        { Type.LibraryMinigameResult, "library_minigame_result_popup" },
        { Type.ArtifactCraftConfirm, "artifact_craft_confirm_popup" },
        { Type.ArtifactCraftPayment, "artifact_craft_payment_popup" },
        { Type.ArtifactCraft, "artifact_craft_popup" },
        { Type.ArtifactCraftResult, "artifact_craft_result_popup" },
        { Type.SpaceFishingResult, "space_fishing_result_popup" },
    };
}
