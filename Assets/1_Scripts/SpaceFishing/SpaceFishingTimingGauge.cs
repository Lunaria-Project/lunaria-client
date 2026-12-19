using UnityEngine;

public class SpaceFishingTimingGauge : MonoBehaviour
{
    [SerializeField] private RectTransform _zoneRectTransform;
    [SerializeField] private RectTransform _lineRectTransform;

    private float _zoneStart;
    private float _zoneEnd;
    private float _lineRatio;

    public void SetZone(float start, float width)
    {
        _zoneStart = start;
        _zoneEnd = start + width;
        _zoneRectTransform.anchorMin = new Vector2(_zoneStart, _zoneRectTransform.anchorMin.y);
        _zoneRectTransform.anchorMax = new Vector2(_zoneEnd, _zoneRectTransform.anchorMax.y);
        _zoneRectTransform.offsetMin = new Vector2(0f, _zoneRectTransform.offsetMin.y);
        _zoneRectTransform.offsetMax = new Vector2(0f, _zoneRectTransform.offsetMax.y);
    }

    public void SetLine(float ratio)
    {
        _lineRatio = ratio;
        _lineRectTransform.anchorMin = new Vector2(_lineRatio, _lineRectTransform.anchorMin.y);
        _lineRectTransform.anchorMax = new Vector2(_lineRatio, _lineRectTransform.anchorMax.y);
        _lineRectTransform.anchoredPosition = new Vector2(0f, _lineRectTransform.anchoredPosition.y);
    }

    public bool IsLineInZone()
    {
        return _lineRatio >= _zoneStart && _lineRatio <= _zoneEnd;
    }
}
