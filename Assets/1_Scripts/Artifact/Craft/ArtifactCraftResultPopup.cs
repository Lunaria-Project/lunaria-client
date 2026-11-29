using Lunaria;
using UnityEngine;

public struct ArtifactCraftResultPopupParameter : IPopupParameter
{
    public int ArtifactItemId { get; init; }
}

public class ArtifactCraftResultPopup : Popup<ArtifactCraftResultPopupParameter>
{
    [SerializeField] private ItemThumbnail _thumbnail;

    protected override void OnShow(ArtifactCraftResultPopupParameter parameter)
    {
        var artifactItemId = parameter.ArtifactItemId;
        if (!UserData.Instance.CreateArtifact(artifactItemId))
        {
            LogManager.LogError($"[ArtifactCraftResultPopup] OnShow: 마도구 제작 실패, craftId({artifactItemId})");
        }

        _thumbnail.SetData(artifactItemId);
    }

    protected override void OnHide() { }
}
