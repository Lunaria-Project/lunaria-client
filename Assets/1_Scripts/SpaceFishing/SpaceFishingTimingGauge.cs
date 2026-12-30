using UnityEngine;

public class SpaceFishingTimingGauge : MonoBehaviour
{
    [SerializeField] private RectTransform _zoneRectTransform;
    [SerializeField] private RectTransform _lineRectTransform;
    [SerializeField, Range(0f, 1f)] private float _zoneMinSize = 0.1f;
    [SerializeField, Range(0f, 1f)] private float _zoneMaxSize = 0.2f;

    private const float MaxRatio = 1f;
    private const float Half = 0.5f;

    private float _zoneStart;
    private float _zoneEnd;
    private float _lineRatio;

    public void SetRandomZone()
    {
        var zoneSize = Random.Range(_zoneMinSize, _zoneMaxSize);
        _zoneStart = Random.Range(0f, MaxRatio - zoneSize);
        _zoneEnd = _zoneStart + zoneSize;
        _zoneRectTransform.anchorMin = new Vector2(_zoneRectTransform.anchorMin.x, _zoneStart);
        _zoneRectTransform.anchorMax = new Vector2(_zoneRectTransform.anchorMax.x, _zoneEnd);
        _zoneRectTransform.offsetMin = new Vector2(_zoneRectTransform.offsetMin.x, 0f);
        _zoneRectTransform.offsetMax = new Vector2(_zoneRectTransform.offsetMax.x, 0f);
    }

    public void SetLine(float ratio)
    {
        _lineRatio = ratio;
        _lineRectTransform.anchorMin = new Vector2(_lineRectTransform.anchorMin.x, _lineRatio);
        _lineRectTransform.anchorMax = new Vector2(_lineRectTransform.anchorMax.x, _lineRatio);
        _lineRectTransform.anchoredPosition = new Vector2(_lineRectTransform.anchoredPosition.x, 0f);
    }

    public bool IsLineInZone()
    {
        // 바가 구간에 조금이라도 걸치면 성공으로 본다
        var gaugeHeight = ((RectTransform)_lineRectTransform.parent).rect.height;
        var lineHalfRatio = _lineRectTransform.rect.height * Half / gaugeHeight;
        return _lineRatio + lineHalfRatio >= _zoneStart && _lineRatio - lineHalfRatio <= _zoneEnd;
    }
}
