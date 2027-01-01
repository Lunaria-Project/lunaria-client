using Lunaria;
using UnityEngine;

public class CommonTooltip : MonoBehaviour
{
    [SerializeField] private RectTransform _rectTransform;
    [SerializeField] private Text _text;

    protected void LateUpdate()
    {
        UpdatePosition();
    }

    public void Show(string message)
    {
        _text.SetText(message);
        gameObject.SetActive(true);
        UpdatePosition();
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private void UpdatePosition()
    {
        if (!GlobalManager.Instance.TryGetMouseWorldPosition(_rectTransform, out var mouseWorldPosition)) return;

        _rectTransform.position = mouseWorldPosition;
        _rectTransform.anchoredPosition += GlobalManager.Instance.CurrentTooltipOffset;
    }
}
