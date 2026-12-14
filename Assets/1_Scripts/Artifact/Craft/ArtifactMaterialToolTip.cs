using Lunaria;
using UnityEngine;

public class ArtifactMaterialToolTip : MonoBehaviour
{
    [SerializeField] private RectTransform _rectTransform;
    [SerializeField] private RectTransform _viewport;
    [SerializeField] private LayoutSwitcher _layoutSwitcher;
    [SerializeField] private Image _itemImage;
    [SerializeField] private Text _nameText;
    [SerializeField] private Text _descriptionText;
    [SerializeField] private float _hideDelaySeconds = 0.5f;

    private const string TopLeftLayoutKey = "TopLeft";
    private const string TopMiddleLayoutKey = "TopMiddle";
    private const string TopRightLayoutKey = "TopRight";
    private const string BottomLeftLayoutKey = "BottomLeft";
    private const string BottomMiddleLayoutKey = "BottomMiddle";
    private const string BottomRightLayoutKey = "BottomRight";

    private const int ColumnCount = 4;
    private const float CellWidth = 115f;
    private const float RowSpacing = 125f;
    private const float BottomOffsetY = 250f;
    private const int BottomLeftCornerIndex = 0;

    private readonly Vector3[] _tooltipCorners = new Vector3[4];
    private readonly Vector3[] _viewportCorners = new Vector3[4];
    private Vector2 _baseAnchoredPosition;
    private bool _isHideReserved;
    private float _hideTimer;

    protected void Awake()
    {
        _baseAnchoredPosition = _rectTransform.anchoredPosition;
    }

    protected void Update()
    {
        if (!_isHideReserved) return;

        _hideTimer += Time.unscaledDeltaTime;
        if (_hideTimer < _hideDelaySeconds) return;
        Hide();
    }

    public void Show(int itemId, int cellIndex)
    {
        _isHideReserved = false;

        // 비활성 상태에서 처음 켜질 때 Awake가 먼저 돌아 기준 위치가 잡히도록 위치 계산 전에 활성화
        gameObject.SetActive(true);

        var itemData = GameData.Instance.GetItemData(itemId);
        _itemImage.SetSprite(ResourceManager.Instance.LoadSprite(itemData.IconResourceKey));
        _nameText.SetText(itemData.Name);
        _descriptionText.SetText(itemData.Description);

        var row = cellIndex / ColumnCount;
        var column = cellIndex % ColumnCount;
        var (topLayoutKey, bottomLayoutKey, offsetX) = column switch
        {
            0 => (TopLeftLayoutKey, BottomLeftLayoutKey, 0f),
            1 => (TopMiddleLayoutKey, BottomMiddleLayoutKey, 0f),
            2 => (TopMiddleLayoutKey, BottomMiddleLayoutKey, CellWidth),
            _ => (TopRightLayoutKey, BottomRightLayoutKey, CellWidth),
        };

        var topPosition = _baseAnchoredPosition + new Vector2(offsetX, -row * RowSpacing);
        _rectTransform.anchoredPosition = topPosition;

        _rectTransform.GetWorldCorners(_tooltipCorners);
        _viewport.GetWorldCorners(_viewportCorners);
        var isOutOfViewport = _tooltipCorners.GetAt(BottomLeftCornerIndex).y < _viewportCorners.GetAt(BottomLeftCornerIndex).y;
        if (isOutOfViewport)
        {
            _rectTransform.anchoredPosition = topPosition + new Vector2(0f, BottomOffsetY);
            _layoutSwitcher.SetLayout(bottomLayoutKey);
        }
        else
        {
            _layoutSwitcher.SetLayout(topLayoutKey);
        }
    }

    public void Hide()
    {
        _isHideReserved = false;
        gameObject.SetActive(false);
    }

    public void HideWithDelay()
    {
        if (!gameObject.activeSelf) return;
        _isHideReserved = true;
        _hideTimer = 0f;
    }
}
