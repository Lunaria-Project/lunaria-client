using Cysharp.Threading.Tasks;
using Lunaria;
using UnityEngine;

public class MinigameReadyPopup : EmptyParamPopup
{
    [SerializeField] private MinigameType _minigameType;
    [SerializeField] private Text _titleText;
    [SerializeField] private Text _descriptionText;

    protected override void OnShow()
    {
        var infoData = GameData.Instance.GetMinigameInfoData(_minigameType);
        _titleText.SetText(infoData.Title);
        _descriptionText.SetText(infoData.Description);
    }

    protected override void OnHide() { }

    private int GetArtifactCutsceneId()
    {
        return _minigameType switch
        {
            MinigameType.Slime        => GameSetting.Instance.SlimeMinigameArtifactCutsceneId,
            MinigameType.PowderPortal => GameSetting.Instance.PowderMinigameArtifactCutsceneId,
            MinigameType.CottonCandy  => GameSetting.Instance.CottonCandyMinigameArtifactCutsceneId,
            _                         => 0,
        };
    }

    private PanelManager.Type GetMinigamePanelType()
    {
        return _minigameType switch
        {
            MinigameType.Slime        => PanelManager.Type.SlimeMinigame,
            MinigameType.PowderPortal => PanelManager.Type.PowderPortalMinigame,
            MinigameType.CottonCandy  => PanelManager.Type.CottonCandyMinigame,
            MinigameType.Library      => PanelManager.Type.LibraryMinigame,
            _                         => PanelManager.Type.None,
        };
    }

    private PopupManager.Type GetInfoPopupType()
    {
        return _minigameType switch
        {
            MinigameType.Slime        => PopupManager.Type.SlimeMinigameInfo,
            MinigameType.PowderPortal => PopupManager.Type.PowderPortalMinigameInfo,
            MinigameType.CottonCandy  => PopupManager.Type.CottonCandyMinigameInfo,
            MinigameType.Library      => PopupManager.Type.LibraryMinigameInfo,
            _                         => PopupManager.Type.None,
        };
    }

    private PopupManager.Type GetReadyPopupType()
    {
        return _minigameType switch
        {
            MinigameType.Slime        => PopupManager.Type.SlimeMinigameReady,
            MinigameType.PowderPortal => PopupManager.Type.PowderPortalMinigameReady,
            MinigameType.CottonCandy  => PopupManager.Type.CottonCandyMinigameReady,
            MinigameType.Library      => PopupManager.Type.LibraryMinigameReady,
            _                         => PopupManager.Type.None,
        };
    }

    public void OnStartButtonClick()
    {
        var infoData = GameData.Instance.GetMinigameInfoData(_minigameType);
        if (!UserData.Instance.HasEnoughUserHp(infoData.RequiredHp)) return;

        var requiredArtifactType = infoData.EquippedArtifactType;
        var hasRequiredArtifact = GameData.Instance.TryGetArtifactData(UserData.Instance.EquippedArtifactId, out var artifactData)
                                  && artifactData.ArtifactType == requiredArtifactType;
        if (!hasRequiredArtifact)
        {
            if (!UserData.Instance.TrySetEquippedArtifact(requiredArtifactType))
            {
                var cutsceneId = GetArtifactCutsceneId();
                if (cutsceneId == 0)
                {
                    var toastMessage = requiredArtifactType switch
                    {
                        ArtifactType.Stick     => LocalizationKey.ToastMessage_NeedStick.Text(),
                        ArtifactType.Powder    => LocalizationKey.ToastMessage_NeedPowder.Text(),
                        ArtifactType.Bubblegun => LocalizationKey.ToastMessage_NeedBubbleGun.Text(),
                        ArtifactType.Grinder   => LocalizationKey.ToastMessage_NeedGrinder.Text(),
                        ArtifactType.Pendant   => LocalizationKey.ToastMessage_NeedPendant.Text(),
                        _                      => string.Empty,
                    };
                    GlobalManager.Instance.ShowToastMessage(toastMessage);
                    return;
                }
                OnHideButtonClick();
                CutsceneManager.Instance.PlayCutscene(cutsceneId).Forget();
                return;
            }
        }
        if (!UserData.Instance.TryUseUserHp(infoData.RequiredHp)) return;

        OnHideButtonClick();
        PanelManager.Instance.ShowPanel(GetMinigamePanelType())
            .SetOnHideAction(() => { MapManager.Instance.RefreshNpc(); });
    }

    public void OnInfoButtonClick()
    {
        OnHideButtonClick();
        PopupManager.Instance.ShowPopup(GetInfoPopupType(), new MinigameInfoPopupParameter { MinigameType = _minigameType })
            .SetOnHideAction(() => { PopupManager.Instance.ShowPopupWithEmptyParameter(GetReadyPopupType()); });
    }

    public void OnFamiliarButtonClick()
    {
        OnHideButtonClick();
        var parameter = new MinigameFamiliarSelectPopupParameter
        {
            MinigameType = _minigameType,
            ReadyPopupType = GetReadyPopupType(),
        };
        PopupManager.Instance.ShowPopup(PopupManager.Type.MinigameFamiliarSelect, parameter);
    }
}
