using Lunaria;
using UnityEngine;
using UnityEngine.Serialization;

public struct ArtifactCraftPopupParameter : IPopupParameter
{
    public int ArtifactItemId { get; init; }
}

public class ArtifactCraftPopup : Popup<ArtifactCraftPopupParameter>
{
    private enum State
    {
        Mixing,
        MixingCompleting,
        Stamping,
        StampCompleting,
        Closed,
    }

    [Header("Mixing")]
    [SerializeField] private GameObject _mixingBlockObject;
    [SerializeField] private DragArea _dragArea;
    [SerializeField] private UnityEngine.UI.Slider _gaugeSlider;
    [SerializeField] private GameObject _gaugeMixingEffectObject;
    [SerializeField] private GameObject _gaugeCompleteEffectObject;
    [SerializeField] private GameObject _mixingEffectObject;
    [SerializeField] private ImageAnimation _mixingAnimation;
    [Tooltip("게이지를 가득 채우는 데 필요한 총 드래그 거리 (화면 높이의 배수)")]
    [SerializeField, Min(0.1f)] private float _requiredDragScreenHeights = 3f;
    [SerializeField] private GameObject _mixingCompleteEffectObject;
    [SerializeField, Min(0f)] private float _mixingCompleteEffectDurationSeconds = 1.5f;

    [Header("Stamping")]
    [SerializeField] private GameObject _stampBlockObject;
    [Tooltip("마우스를 따라다니는 도장 이미지 (Raycast Target 꺼야 함)")]
    [SerializeField] private Image _stampImage;
    [SerializeField] private RectTransform _stampRectTransform;

    [FormerlySerializedAs("_completeEffectObject")]
    [SerializeField] private GameObject _stampCompleteEffectObject;
    [FormerlySerializedAs("_completeEffectDurationSeconds")]
    [SerializeField, Min(0f)] private float _stampCompleteEffectDurationSeconds = 1.5f;

    private const float IdleGuideDelaySeconds = 5f;
    private static readonly string[] StampSpriteKeys = { "ui_circle_frame", "ui_heart_frame", "ui_star_frame", };

    private int _artifactItemId;
    private State _state;
    private bool _isPressed;
    private bool _isMixing;
    private float _idleTimer;
    private float _completeTimer;

    protected void Awake()
    {
        _dragArea.SetPointerAction(OnAreaPointerDown, OnAreaPointerUp);
        _dragArea.SetDragInsideAction(OnAreaDragInside);
    }

    protected void Update()
    {
        switch (_state)
        {
            case State.Mixing:
            {
                if (_isPressed)
                {
                    if (_gaugeSlider.value > 0.01f && !_gaugeMixingEffectObject.activeSelf)
                    {
                        _gaugeMixingEffectObject.SetActive(true);
                    }
                    if (_gaugeSlider.value > 0.98f && _gaugeMixingEffectObject.activeSelf)
                    {
                        _gaugeMixingEffectObject.SetActive(false);
                    }
                    return;
                }

                _idleTimer += Time.unscaledDeltaTime;
                if (_idleTimer < IdleGuideDelaySeconds) return;

                _idleTimer = 0f;
                GlobalManager.Instance.ShowToastMessage("브루와 재료를 막대로 섞어달라는 로컬키 필요"); // TODO(지선)
                break;
            }
            case State.MixingCompleting:
            {
                _completeTimer += Time.unscaledDeltaTime;
                if (_completeTimer < _mixingCompleteEffectDurationSeconds) return;

                _gaugeCompleteEffectObject.SetActive(true);
                _gaugeMixingEffectObject.SetActive(false);

                _state = State.Stamping;
                _mixingCompleteEffectObject.SetActive(false);
                _mixingBlockObject.SetActive(false);

                var stampSpriteKey = StampSpriteKeys.GetAt(Random.Range(0, StampSpriteKeys.Length));
                _stampImage.SetSprite(ResourceManager.Instance.LoadSprite(stampSpriteKey));
                _stampBlockObject.SetActive(true);
                break;
            }
            case State.Stamping:
            {
                if (!GlobalManager.Instance.TryGetMouseWorldPosition(_stampRectTransform, out var stampWorldPosition)) return;
                _stampRectTransform.position = stampWorldPosition;
                break;
            }
            case State.StampCompleting:
            {
                _completeTimer += Time.unscaledDeltaTime;
                if (_completeTimer < _stampCompleteEffectDurationSeconds) return;

                _state = State.Closed;
                OnHideButtonClick();
                PopupManager.Instance.ShowPopup(PopupManager.Type.ArtifactCraftResult, new ArtifactCraftResultPopupParameter
                {
                    ArtifactItemId = _artifactItemId,
                });
                break;
            }
        }
    }

    protected override void OnShow(ArtifactCraftPopupParameter parameter)
    {
        _artifactItemId = parameter.ArtifactItemId;
        _state = State.Mixing;
        _isPressed = false;
        _isMixing = false;
        _idleTimer = 0f;
        _completeTimer = 0f;
        _mixingAnimation.Stop();
        _gaugeSlider.normalizedValue = 0f;
        _gaugeCompleteEffectObject.SetActive(false);
        _gaugeMixingEffectObject.SetActive(false);
        _mixingBlockObject.SetActive(true);
        _mixingEffectObject.SetActive(false);
        _mixingCompleteEffectObject.SetActive(false);
        _stampBlockObject.SetActive(false);
        _stampCompleteEffectObject.SetActive(false);
    }

    protected override void OnHide() { }

    private void OnAreaPointerDown()
    {
        _isPressed = true;
        _idleTimer = 0f;
        _mixingEffectObject.SetActive(_state is State.Mixing);

        _isMixing = _state is State.Mixing;
        if (_isMixing)
        {
            _mixingAnimation.Play();
        }
    }

    private void OnAreaPointerUp()
    {
        _isPressed = false;
        _idleTimer = 0f;
        _mixingEffectObject.SetActive(false);

        if (_isMixing)
        {
            _isMixing = false;
            _mixingAnimation.Stop();
        }
    }

    private void OnAreaDragInside(Vector2 screenDelta)
    {
        if (_state is not State.Mixing) return;

        _gaugeSlider.normalizedValue += screenDelta.magnitude / (Screen.height * _requiredDragScreenHeights);
        if (_gaugeSlider.normalizedValue < 1f) return;

        _state = State.MixingCompleting;
        _completeTimer = 0f;
        _mixingEffectObject.SetActive(false);
        _mixingCompleteEffectObject.SetActive(true);

        _isMixing = false;
        _mixingAnimation.Stop();
    }

    public void OnStampAreaButtonClick()
    {
        if (_state is not State.Stamping) return;

        _state = State.StampCompleting;
        _completeTimer = 0f;
        _stampCompleteEffectObject.SetActive(true);
    }
}