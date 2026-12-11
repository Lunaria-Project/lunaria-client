using System;
using DG.Tweening;
using Lunaria;
using UnityEngine;

public enum ArtifactCraftPhaseType
{
    PlaceMaterial,
    PullLever,
    OpenPopup,
    Complete,
}

public class ArtifactCraftPhaseBlock : MonoBehaviour
{
    [Serializable]
    private class ArtifactCraftPhase
    {
        public ArtifactCraftPhaseType Type;
        public RectTransform RectTransform;
        public LayoutSwitcher LayoutSwitcher;
    }

    [SerializeField] private RectTransform _viewport;
    [SerializeField] private RectTransform _container;
    [SerializeField] private ArtifactCraftPhase[] _phases;
    [Tooltip("현재 단계를 정렬할 위치의 뷰포트 중심 기준 Y 오프셋 (+위, -아래)")]
    [SerializeField] private float _centerOffsetY;

    [Header("Layout Heights")]
    [SerializeField] private float _currentHeight;
    [SerializeField] private float _nearHeight;
    [SerializeField] private float _farHeight;
    [SerializeField] private float _spacing;

    private const string CurrentLayoutKey = "Current";
    private const string NearLayoutKey = "Near";
    private const string FarLayoutKey = "Far";
    private const float MoveDurationSeconds = 0.3f;

    private Tween _moveTween;

    public void SetPhase(ArtifactCraftPhaseType currentType, bool isAnimated)
    {
        ArtifactCraftPhase currentPhase = null;
        foreach (var phase in _phases)
        {
            if (phase.Type != currentType) continue;
            currentPhase = phase;
            break;
        }
        LogManager.Assert(currentPhase != null, $"[ArtifactCraftPhaseBlock] SetPhase: Phase not found, type({currentType})");
        if (currentPhase == null) return;

        // 레이아웃 변경으로 높이가 바뀌기 전 위치를 기억해서, 재계산 후 현재 단계가 튀지 않도록 보정
        var phaseRectTransform = currentPhase.RectTransform;
        var beforeCenterY = phaseRectTransform.TransformPoint(phaseRectTransform.rect.center).y;

        // 배열 순서대로 컨테이너 상단부터 높이 + 간격만큼 쌓아서 배치
        var topY = _container.rect.yMax;
        foreach (var phase in _phases)
        {
            var phaseDistance = Mathf.Abs((int)phase.Type - (int)currentType);
            var (layoutKey, height) = phaseDistance switch
            {
                0 => (CurrentLayoutKey, _currentHeight),
                1 => (NearLayoutKey, _nearHeight),
                _ => (FarLayoutKey, _farHeight),
            };
            phase.LayoutSwitcher.SetLayout(layoutKey);

            var rectTransform = phase.RectTransform;
            rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
            var localPosition = rectTransform.localPosition;
            localPosition.y = topY - rectTransform.rect.yMax;
            rectTransform.localPosition = localPosition;
            topY -= height + _spacing;
        }

        var afterCenterY = phaseRectTransform.TransformPoint(phaseRectTransform.rect.center).y;

        StopMove();

        var containerPosition = _container.position;
        containerPosition.y += beforeCenterY - afterCenterY;
        _container.position = containerPosition;

        var viewportCenterY = _viewport.TransformPoint(_viewport.rect.center + new Vector2(0f, _centerOffsetY)).y;
        var targetY = containerPosition.y + (viewportCenterY - beforeCenterY);
        if (!isAnimated)
        {
            containerPosition.y = targetY;
            _container.position = containerPosition;
            return;
        }

        _moveTween = _container
            .DOMoveY(targetY, MoveDurationSeconds)
            .SetEase(Ease.OutCubic)
            .SetUpdate(true)
            .OnComplete(() => _moveTween = null);
    }

    public void StopMove()
    {
        _moveTween?.Kill();
        _moveTween = null;
    }
}
