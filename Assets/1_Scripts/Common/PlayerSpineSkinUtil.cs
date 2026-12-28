using JetBrains.Annotations;
using Spine;
using Spine.Unity;
using Spine.Unity.AttachmentTools;

public static class PlayerSpineSkinUtil
{
    public static void ApplyArtifactSkin(SkeletonAnimation skeletonAnimation)
    {
        var skeleton = skeletonAnimation.Skeleton;
        var artifactSkin = CreateArtifactSkin(skeletonAnimation);

        skeleton.SetSkin(artifactSkin ?? skeleton.Data.DefaultSkin);
        skeleton.SetupPoseSlots();
        skeletonAnimation.AnimationState.Apply(skeleton);
    }

    [CanBeNull]
    private static Skin CreateArtifactSkin(SkeletonAnimation skeletonAnimation)
    {
        var skeletonData = skeletonAnimation.Skeleton.Data;
        var artifactItemId = UserData.Instance.EquippedArtifactId;
        if (artifactItemId == 0) return null;

        var resourceKey = GameData.Instance.GetArtifactData(artifactItemId).ResourceKey;
        if (string.IsNullOrEmpty(resourceKey)) return null;

        var sprite = ResourceManager.Instance.LoadSprite(resourceKey);
        if (sprite == null)
        {
            LogManager.LogError($"[PlayerSpineSkinUtil] {resourceKey}: 아티팩트 스파인 이미지를 찾을 수 없습니다.");
            return null;
        }

        var slotData = skeletonData.FindSlot(NameContainer.SpineSlot.Artifact);
        var sourceSkin = skeletonData.FindSkin(NameContainer.SpineSkin.Artifact);
        if (slotData == null || sourceSkin == null)
        {
            LogManager.LogError($"[PlayerSpineSkinUtil] {skeletonAnimation.SkeletonDataAsset.name}: 아티팩트 슬롯 또는 스킨을 찾을 수 없습니다. Slot: {NameContainer.SpineSlot.Artifact}, Skin: {NameContainer.SpineSkin.Artifact}");
            return null;
        }

        var sourceAttachment = sourceSkin.GetAttachment(slotData.Index, NameContainer.SpineAttachment.Artifact);
        if (sourceAttachment == null)
        {
            LogManager.LogError($"[PlayerSpineSkinUtil] {skeletonAnimation.SkeletonDataAsset.name}: 아티팩트 어태치먼트를 찾을 수 없습니다. Attachment: {NameContainer.SpineAttachment.Artifact}");
            return null;
        }

        // SkeletonDataAsset은 캐싱되어 공유되므로 원본 어태치먼트를 수정하면 같은 스켈레톤을 쓰는 모든 캐릭터가 함께 바뀐다.
        var replacedAttachment = sourceAttachment.Copy();
        var sourceMaterial = skeletonAnimation.SkeletonDataAsset.atlasAssets.GetAt(0).PrimaryMaterial;
        replacedAttachment.SetRegion(sprite, sourceMaterial, useOriginalRegionScale: true);

        // 교체하지 않는 파츠는 Skeleton.GetAttachment의 DefaultSkin 폴백으로 원본을 그대로 사용한다.
        var artifactSkin = new Skin(resourceKey);
        artifactSkin.SetAttachment(slotData.Index, NameContainer.SpineAttachment.Artifact, replacedAttachment);
        return artifactSkin;
    }
}
