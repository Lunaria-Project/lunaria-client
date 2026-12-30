using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 낚싯대 끝과 찌를 잇는 곡선을 그린다.
/// </summary>
public class SpaceFishingLine : MaskableGraphic
{
    [SerializeField] private float _thickness = 3f;

    private const int SegmentCount = 24;
    private const float Half = 0.5f;

    private Vector2 _startPoint;
    private Vector2 _endPoint;
    private float _bendRatio;

    protected override void OnDisable()
    {
        DOTween.Kill(this);
        base.OnDisable();
    }

    public void SetPoints(Vector3 startWorldPosition, Vector3 endWorldPosition)
    {
        _startPoint = transform.InverseTransformPoint(startWorldPosition);
        _endPoint = transform.InverseTransformPoint(endWorldPosition);
        SetVerticesDirty();
    }

    /// <summary>
    /// 줄 길이 대비 휘는 정도. 양수면 위로 휘고, 음수면 아래로 처진다.
    /// </summary>
    public void SetBendRatio(float bendRatio)
    {
        DOTween.Kill(this);
        _bendRatio = bendRatio;
        SetVerticesDirty();
    }

    public void PlayBendRatio(float bendRatio, float duration)
    {
        DOTween.Kill(this);
        DOTween.To(() => _bendRatio, value => _bendRatio = value, bendRatio, duration)
            .SetEase(Ease.InOutSine)
            .SetTarget(this)
            .OnUpdate(SetVerticesDirty);
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        var distance = Vector2.Distance(_startPoint, _endPoint);
        if (Mathf.Approximately(distance, 0f)) return;

        // 2차 베지어 곡선은 조절점 높이의 절반만큼 휜다
        var controlPoint = (_startPoint + _endPoint) * Half + Vector2.up * (distance * _bendRatio / Half);
        for (var i = 0; i <= SegmentCount; i++)
        {
            var t = (float)i / SegmentCount;
            var toControl = Vector2.Lerp(_startPoint, controlPoint, t);
            var toEnd = Vector2.Lerp(controlPoint, _endPoint, t);
            var point = Vector2.Lerp(toControl, toEnd, t);
            var normal = Vector2.Perpendicular((toEnd - toControl).normalized) * (_thickness * Half);

            vh.AddVert(point + normal, color, Vector4.zero);
            vh.AddVert(point - normal, color, Vector4.zero);
            if (i == 0) continue;

            var index = vh.currentVertCount;
            vh.AddTriangle(index - 4, index - 2, index - 1);
            vh.AddTriangle(index - 4, index - 1, index - 3);
        }
    }
}
