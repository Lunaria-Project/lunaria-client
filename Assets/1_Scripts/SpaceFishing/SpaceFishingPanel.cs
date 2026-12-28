using DG.Tweening;
using Lunaria;
using UnityEngine;

public class SpaceFishingPanel : Panel<SpaceFishingPanel>
{
    private enum State
    {
        Idle,
        Casting, // 찌 던지기 전 힘 조절
        Throwing, // 찌 던지기
        Waiting, // 입질 기다리기
        Timing, // 타이밍 맞추기
        Reeling, // 릴 감기 (연타)
    }

    [SerializeField] private GameObject _infoObject;
    [SerializeField] private ItemThumbnail[] _rewardThumbnails;
    [SerializeField] private GameObject _moreRewardButton;
    [SerializeField] private Text _moreRewardCount;

    [Header("Player")]
    [SerializeField] private SpaceFishingPlayer _player;

    [Header("Cast")]
    [SerializeField] private SimpleGauge _castGauge;
    [SerializeField] private float _castGaugeSpeed = 1f;
    [SerializeField] private float _castMinDistance = 150f;
    [SerializeField] private float _castMaxDistance = 600f;
    [SerializeField] private PolygonCollider2D _castArea;

    [Header("Fishing Float")]
    [SerializeField] private RectTransform _fishingFloatRectTransform;
    [SerializeField] private float _throwDuration = 0.6f;
    [SerializeField] private float _throwJumpPower = 150f;
    [SerializeField] private float _waveHeight = 6f;
    [SerializeField] private float _waveDuration = 0.8f;

    [Header("Fishing Line")]
    [SerializeField] private RectTransform _rodTipPoint;
    [SerializeField] private RectTransform _fishingLineRectTransform;

    [Header("Bite")]
    [SerializeField] private float _biteWaitTime = 3f;

    [Header("Timing")]
    [SerializeField] private SpaceFishingTimingGauge _timingGauge;
    [SerializeField] private float _timingLineSpeed = 1.5f;
    [SerializeField, Range(0f, 1f)] private float _timingZoneWidth = 0.15f;

    [Header("Reeling")]
    [SerializeField] private SimpleGauge _reelGauge;
    [SerializeField, Range(0f, 1f)] private float _reelStartRatio = 0.3f;
    [SerializeField] private float _reelAmountPerPress = 0.08f;
    [SerializeField] private float _reelDecayPerSecond = 0.2f;

    private const float MaxRatio = 1f;
    private const int ThrowJumpCount = 1;
    private const int InfiniteLoops = -1;

    private State _state = State.Idle;
    private float _stateElapsedTime;
    private float _castRatio;
    private float _timingLineRatio;
    private float _reelRatio;

    #region Update

    protected void Update()
    {
        if (PopupManager.Instance.IsShownAnyPopup || InputManager.Instance.IsBlocked)
        {
            _player.StopMove();
            return;
        }

        _stateElapsedTime += Time.deltaTime;
        UpdateState();
        UpdateInput();
    }

    protected void LateUpdate()
    {
        // TODO(지선): 낚싯대 끝(_rodTipPoint)을 스파인 본을 따라가도록 변경 (BoneFollowerGraphic)
        UpdateFishingLine();
    }

    private void UpdateFishingLine()
    {
        if (!_fishingLineRectTransform.gameObject.activeSelf) return;

        var lineParent = _fishingLineRectTransform.parent;
        Vector2 start = lineParent.InverseTransformPoint(_rodTipPoint.position);
        Vector2 end = lineParent.InverseTransformPoint(_fishingFloatRectTransform.position);
        var direction = end - start;

        _fishingLineRectTransform.localPosition = start;
        _fishingLineRectTransform.sizeDelta = new Vector2(direction.magnitude, _fishingLineRectTransform.sizeDelta.y);
        _fishingLineRectTransform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
    }

    private void UpdateState()
    {
        switch (_state)
        {
            case State.Idle:
            {
                _player.UpdateMove(Time.deltaTime);
                break;
            }
            case State.Casting:
            {
                _castRatio = Mathf.PingPong(_stateElapsedTime * _castGaugeSpeed, MaxRatio);
                _castGauge.normalizedValue = _castRatio;
                break;
            }
            case State.Waiting:
            {
                if (_stateElapsedTime >= _biteWaitTime)
                {
                    ChangeState(State.Timing);
                }
                break;
            }
            case State.Timing:
            {
                _timingLineRatio = Mathf.PingPong(_stateElapsedTime * _timingLineSpeed, MaxRatio);
                _timingGauge.SetLine(_timingLineRatio);
                break;
            }
            case State.Reeling:
            {
                _reelRatio = Mathf.Max(0f, _reelRatio - _reelDecayPerSecond * Time.deltaTime);
                _reelGauge.normalizedValue = _reelRatio;
                if (_reelRatio <= 0f)
                {
                    LogManager.Log("[SpaceFishing] Panel: 릴링 실패");
                    ChangeState(State.Idle);
                }
                break;
            }
        }
    }

    private void UpdateInput()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (_state is not State.Idle) return;
            HidePanel();
        }
        else if (Input.GetKeyDown(KeyCode.Space))
        {
            OnSpaceKeyDown();
        }
        else if (Input.GetKeyDown(KeyCode.F))
        {
            if (_state is State.Idle) return;
            LogManager.Log("[SpaceFishing] Panel: 낚시 취소");
            ChangeState(State.Idle);
        }
    }

    private void OnSpaceKeyDown()
    {
        switch (_state)
        {
            case State.Idle:
            {
                ChangeState(State.Casting);
                break;
            }
            case State.Casting:
            {
                ChangeState(State.Throwing);
                break;
            }
            case State.Timing:
            {
                if (_timingGauge.IsLineInZone())
                {
                    ChangeState(State.Reeling);
                }
                else
                {
                    LogManager.Log($"[SpaceFishing] Panel: 판정 실패 line={_timingLineRatio:0.##}");
                    ChangeState(State.Idle);
                }
                break;
            }
            case State.Reeling:
            {
                _reelRatio = Mathf.Min(MaxRatio, _reelRatio + _reelAmountPerPress);
                _reelGauge.normalizedValue = _reelRatio;
                if (_reelRatio >= MaxRatio)
                {
                    LogManager.Log("[SpaceFishing] Panel: 낚시 성공");
                    ChangeState(State.Idle);
                }
                break;
            }
        }
    }

    #endregion

    protected override void OnShow(params object[] args)
    {
        var artifactData = GameData.Instance.GetArtifactData(UserData.Instance.EquippedArtifactId);
        if (artifactData.ArtifactType is not ArtifactType.Stick)
        {
            LogManager.LogErrorPack($"[SpaceFishing] Panel: {ArtifactType.Stick.GetDisplayName()}이(가) 장착되지 않았습니다.", artifactData.ArtifactType);
            HidePanel();
            return;
        }

        GlobalManager.Instance.IsMinigamePlaying = true;
        _infoObject.SetActive(true);
        _moreRewardButton.SetActive(false);
        ChangeState(State.Idle);
        _player.RefreshSkin();
    }

    protected override void OnHide()
    {
        GlobalManager.Instance.IsMinigamePlaying = false;
        ChangeState(State.Idle);
    }

    private void ChangeState(State state)
    {
        _state = state;
        _stateElapsedTime = 0f;
        _player.StopMove();

        _castGauge.gameObject.SetActive(_state is State.Casting);
        _timingGauge.gameObject.SetActive(_state is State.Timing);
        _reelGauge.gameObject.SetActive(_state is State.Reeling);

        var isFishingFloatVisible = _state is State.Throwing or State.Waiting or State.Timing or State.Reeling;
        _fishingFloatRectTransform.gameObject.SetActive(isFishingFloatVisible);
        _fishingLineRectTransform.gameObject.SetActive(isFishingFloatVisible);

        switch (_state)
        {
            case State.Idle:
            {
                DOTween.Kill(_fishingFloatRectTransform);
                break;
            }
            case State.Casting:
            {
                _castRatio = 0f;
                _castGauge.normalizedValue = _castRatio;
                break;
            }
            case State.Throwing:
            {
                LogManager.Log($"[SpaceFishing] Panel: 찌 던지기 ratio={_castRatio:0.##}");
                DOTween.Kill(_fishingFloatRectTransform);
                _fishingFloatRectTransform.position = _player.transform.position;
                var castDistance = Mathf.Lerp(_castMinDistance, _castMaxDistance, _castRatio);
                var targetPosition = _fishingFloatRectTransform.anchoredPosition + _player.LookDirection * castDistance;
                _fishingFloatRectTransform.position = _rodTipPoint.position;
                _fishingFloatRectTransform.DOJumpAnchorPos(targetPosition, _throwJumpPower, ThrowJumpCount, _throwDuration)
                    .OnComplete(() =>
                    {
                        if (_castArea.OverlapPoint(_fishingFloatRectTransform.position))
                        {
                            ChangeState(State.Waiting);
                        }
                        else
                        {
                            LogManager.Log("[SpaceFishing] Panel: 찌 던지기 실패 (낚시 영역 밖)");
                            ChangeState(State.Idle);
                        }
                    });
                break;
            }
            case State.Waiting:
            {
                _fishingFloatRectTransform.DOAnchorPosY(_fishingFloatRectTransform.anchoredPosition.y + _waveHeight, _waveDuration)
                    .SetEase(Ease.InOutSine)
                    .SetLoops(InfiniteLoops, LoopType.Yoyo);
                break;
            }
            case State.Timing:
            {
                _timingLineRatio = 0f;
                _timingGauge.SetZone(Random.Range(0f, MaxRatio - _timingZoneWidth), _timingZoneWidth);
                _timingGauge.SetLine(_timingLineRatio);
                break;
            }
            case State.Reeling:
            {
                _reelRatio = _reelStartRatio;
                _reelGauge.normalizedValue = _reelRatio;
                break;
            }
        }
    }

    public void OnInfoButtonClick()
    {
        _infoObject.SetActive(!_infoObject.activeSelf);
    }
}