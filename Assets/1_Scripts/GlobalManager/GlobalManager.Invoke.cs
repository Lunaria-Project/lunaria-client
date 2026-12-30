using Cysharp.Threading.Tasks;

public partial class GlobalManager
{
    public void InvokeNpcFunction(NpcMenuFunctionType functionType, int functionValue)
    {
        switch (functionType)
        {
            case NpcMenuFunctionType.PlayCutscene:
            {
                CutsceneManager.Instance.PlayCutscene(functionValue).Forget();
                break;
            }
            case NpcMenuFunctionType.PlaySlimeMinigame:
            {
                PopupManager.Instance.ShowPopupWithEmptyParameter(PopupManager.Type.SlimeMinigameReady);
                break;
            }
            case NpcMenuFunctionType.PlayPowderPortalMinigame:
            {
                PopupManager.Instance.ShowPopupWithEmptyParameter(PopupManager.Type.PowderPortalMinigameReady);
                break;
            }
            case NpcMenuFunctionType.PlayCottonCandyMinigame:
            {
                PopupManager.Instance.ShowPopupWithEmptyParameter(PopupManager.Type.CottonCandyMinigameReady);
                break;
            }
            case NpcMenuFunctionType.PlayLibraryMinigame:
            {
                PopupManager.Instance.ShowPopupWithEmptyParameter(PopupManager.Type.LibraryMinigameReady);
                break;
            }
            case NpcMenuFunctionType.ShowArtifactPanel:
            {
                PanelManager.Instance.ShowPanel(PanelManager.Type.Artifact, ArtifactPanel.ArtifactTabType.Craft);
                break;
            }
            case NpcMenuFunctionType.ShowSpaceFishingPanel:
            {
                if (!UserData.Instance.HasEnoughUserHp(GameSetting.Instance.SpaceFishingCastHp)) break;
                if (!UserData.Instance.HasEmptyInventorySlot()) break;

                var hasStick = GameData.Instance.TryGetArtifactData(UserData.Instance.EquippedArtifactId, out var artifactData)
                               && artifactData.ArtifactType is ArtifactType.Stick;
                if (!hasStick && !UserData.Instance.TrySetEquippedArtifact(ArtifactType.Stick))
                {
                    ShowToastMessage(LocalizationKey.ToastMessage_NeedStick.Text());
                    break;
                }
                PanelManager.Instance.ShowPanel(PanelManager.Type.SpaceFishing);
                break;
            }
            case NpcMenuFunctionType.FinishDay:
            {
                var parameter = new SystemTwoButtonParameter
                {
                    Description = "하루를 종료?", // TODO: 로컬키로 교체
                    ConfirmButtonText = LocalizationKey.ConfirmButton,
                    CancelButtonText = LocalizationKey.CancelButton,
                    OnConfirm = GameTimeManager.Instance.FinishDayByBed,
                };
                PopupManager.Instance.ShowPopup(PopupManager.Type.SystemButton, parameter);
                break;
            }
            default:
            {
                LogManager.LogErrorPack("Undefined NPC menu function type", functionType);
                break;
            }
        }
    }
}