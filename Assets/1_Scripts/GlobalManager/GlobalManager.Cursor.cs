using System;
using System.Collections.Generic;
using Lunaria;
using UnityEngine;

public enum CursorType
{
    DefaultEmpty,
    Default,
    BubbleGun,
    CottonCandyStick,
}

public partial class GlobalManager
{
    [Serializable] public class SerializedCursorData : SerializedDictionary<CursorType, CursorData> { }

    [Serializable] public struct CursorData
    {
        public Sprite[] Sprites;
        public Vector2 Offset;
        public float Scale;
        public CursorLayout Layout;
        public bool ShowEffect;
        public Vector2 TooltipOffset;
    }
    
    public enum CursorLayout
    {
        A,
        B,
        C,
    }

    [Header("Cursor")]
    [SerializeField] private RectTransform _cursorRectTransform;
    [SerializeField] private RectTransform _cursorImageRectTransform;
    [SerializeField] private Image _cursorImage;
    [SerializeField] private float _spriteDuration = 0.2f;
    [SerializeField] private SerializedCursorData _cursorPrefix = new();
    [SerializeField] private LayoutSwitcher _layoutSwitcher;
    [SerializeField] private GameObject _cursorEffect;
    [SerializeField] private GameObject _starEffect;
    [SerializeField] private RectTransform[] _clickEffectRectTransforms;

    private readonly List<Sprite> _currentCursorSprites = new();
    private CursorType _currentCursorType;
    private Vector2 _currentTooltipOffset;
    private int _currentCursorIndex;
    private float _lastSpriteChangeTime;
    private Vector3 _lastMousePosition;
    private float _mouseIdleTime;
    private int _clickEffectIndex;

    private const float _starEffectIdleDuration = 0.37f;

    public Vector2 CurrentTooltipOffset => _currentTooltipOffset;

    public void SetDefaultCursor()
    {
        SetCursor(GetDefaultCursorType());
    }

    private void OnFamiliarChanged()
    {
        // 미니게임 전용 커서를 쓰는 중에는 바꾸지 않는다
        if (_currentCursorType is not (CursorType.Default or CursorType.DefaultEmpty)) return;
        if (_currentCursorType == GetDefaultCursorType()) return;

        SetDefaultCursor();
    }

    private static CursorType GetDefaultCursorType()
    {
        return UserData.Instance.HasSummonedFamiliar ? CursorType.Default : CursorType.DefaultEmpty;
    }

    public void SetCursor(CursorType cursorType)
    {
        _currentCursorSprites.Clear();
        if (!_cursorPrefix.TryGetValue(cursorType, out var data))
        {
            LogManager.LogErrorPack("GlobalManager.Cursor: prefix를 찾을 수 없습니다.", cursorType);
            return;
        }
        _currentCursorType = cursorType;
        _currentTooltipOffset = data.TooltipOffset;
        _currentCursorSprites.AddRange(data.Sprites);
        if (_currentCursorSprites.IsNullOrEmpty())
        {
            _cursorRectTransform.SetActive(false);
            return;
        }
        _currentCursorIndex = 0;
        _lastSpriteChangeTime = 0;

        _cursorRectTransform.SetActive(true);
        _cursorImageRectTransform.anchoredPosition = data.Offset;
        _cursorImageRectTransform.SetLocalScale(data.Scale);
        
        _layoutSwitcher.SetLayout(data.Layout.ToString());

        _cursorEffect.SetActive(data.ShowEffect);
        // cursor Image가 상위 오브젝트로 있기 때문에 scale 상쇄
        _cursorEffect.transform.SetLocalScale(1 / data.Scale);

        UpdateCursor();
    }

    private void UpdateCursor()
    {
        if (_currentCursorSprites.IsNullOrEmpty()) return;

        if (TryGetMouseWorldPosition(_cursorRectTransform, out var cursorWorldPosition))
        {
            _cursorRectTransform.position = cursorWorldPosition;
        }

        UpdateStarEffect();
        UpdateClickEffect();

        if (Time.unscaledTime - _lastSpriteChangeTime < _spriteDuration) return;

        _lastSpriteChangeTime = Time.unscaledTime;

        _currentCursorIndex++;
        if (_currentCursorIndex >= _currentCursorSprites.Count)
        {
            _currentCursorIndex = 0;
        }
        _cursorImage.SetSprite(_currentCursorSprites.GetAt(_currentCursorIndex));
    }

    private void UpdateStarEffect()
    {
        var mousePosition = Input.mousePosition;
        if (mousePosition != _lastMousePosition)
        {
            _lastMousePosition = mousePosition;
            _mouseIdleTime = 0f;
            _starEffect.SetActive(true);
            return;
        }

        if (_mouseIdleTime >= _starEffectIdleDuration) return;

        _mouseIdleTime += Time.unscaledDeltaTime;
        if (_mouseIdleTime >= _starEffectIdleDuration)
        {
            _starEffect.SetActive(false);
        }
    }

    private void UpdateClickEffect()
    {
        if (!Input.GetMouseButtonDown(0)) return;
        if (_clickEffectRectTransforms.IsNullOrEmpty()) return;

        var clickEffect = _clickEffectRectTransforms[_clickEffectIndex];
        if (!TryGetMouseWorldPosition(clickEffect, out var clickWorldPosition)) return;

        clickEffect.position = clickWorldPosition;
        clickEffect.SetActive(false);
        clickEffect.SetActive(true);

        _clickEffectIndex = (_clickEffectIndex + 1) % _clickEffectRectTransforms.Length;
    }

    private void HideUserCursor()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.None;
    }
}