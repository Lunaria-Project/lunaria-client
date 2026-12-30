using System.Collections.Generic;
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
        ThrowFailed, // 낚시 영역 밖에 떨어진 찌를 잠시 보여주기
        Waiting, // 입질 기다리기
        Biting, // 느낌표가 뜬 동안 스페이스바로 낚아채기
        Timing, // 타이밍 맞추기
        TimingResult, // 멈춘 바와 판정 결과를 잠시 보여주기
        Reeling, // 릴 감기 (연타)
        Catching, // 낚은 아이템이 찌에 걸려 올라오기
        Retrieving, // 실패 후 찌를 낚싯대 끝으로 회수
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
    [SerializeField] private float _throwFailShowTime = 1f;
    [SerializeField] private float _retrieveDuration = 0.25f;
    [SerializeField] private float _waveHeight = 6f;
    [SerializeField] private float _waveDuration = 0.8f;

    [Header("Fishing Line")]
    [SerializeField] private RectTransform _rodTipPoint;
    [SerializeField] private SpaceFishingLine _fishingLine;
    [SerializeField] private float _lineThrowBendRatio = 0.25f;
    [SerializeField] private float _lineSagRatio = 0.1f;
    [SerializeField] private float _lineBendDuration = 0.3f;

    [Header("Bite")]
    [SerializeField] private SpaceFishingShadow[] _shadows;
    [SerializeField] private float _biteWaitTime = 3f;
    [SerializeField] private float _biteLimitTime = 1f;

    [Header("Timing")]
    [SerializeField] private SpaceFishingTimingGauge _timingGauge;
    [SerializeField] private float _timingLineSpeed = 1.5f;
    [SerializeField] private float _timingResultShowTime = 0.5f;

    [Header("Reeling")]
    [SerializeField] private SimpleGauge _reelGauge;
    [SerializeField, Range(0f, 1f)] private float _reelStartRatio = 0.3f;
    [SerializeField] private float _reelAmountPerPress = 0.08f;
    [SerializeField] private float _reelDecayPerSecond = 0.2f;
    [SerializeField] private float _reelLimitTime = 20f;

    [Header("Catch")]
    [SerializeField] private ItemThumbnail _catchThumbnail;
    [SerializeField] private float _catchJumpDuration = 0.6f;
    [SerializeField] private float _catchJumpPower = 200f;
    [SerializeField] private float _catchHangLength = 40f;
    [SerializeField] private float _catchShowTime = 0.5f;

    private const float MaxRatio = 1f;
    private const int JumpCount = 1;
    private const int InfiniteLoops = -1;
    private const int MaxMoreRewardCount = 99;

    private State _state = State.Idle;
    private float _stateElapsedTime;
    private float _castRatio;
    private SpaceFishingShadow _targetShadow;
    private float _timingLineRatio;
    private bool _isTimingSuccess;
    private float _reelRatio;
    private (int Id, int Quantity) _catchReward;
    private int _caughtCount;
    private readonly List<(int Id, long Quantity)> _rewards = new();

    #region Update

    protected void Update()
    {
        if (PopupManager.Instance.IsShownAnyPopup || InputManager.Instance.IsBlocked)
        {
            _player.StopMove();
            return;
        }

        // 플레이어가 마지막으로 본 게이지 위치로 판정하도록 입력을 먼저 처리한다
        UpdateInput();
        _stateElapsedTime += Time.deltaTime;
        foreach (var shadow in _shadows)
        {
            shadow.UpdateMove(Time.deltaTime);
        }
        UpdateState();
    }

    protected void LateUpdate()
    {
        // TODO(지선): 낚싯대 끝(_rodTipPoint)을 스파인 본을 따라가도록 변경 (BoneFollowerGraphic)
        if (!_fishingLine.gameObject.activeSelf) return;
        _fishingLine.SetPoints(_rodTipPoint.position, _fishingFloatRectTransform.position);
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
            case State.ThrowFailed:
            {
                if (_stateElapsedTime >= _throwFailShowTime)
                {
                    ChangeState(State.Retrieving);
                }
                break;
            }
            case State.Waiting:
            {
                if (_targetShadow == null)
                {
                    FindTargetShadow();
                }
                else if (_targetShadow.IsBiting)
                {
                    ChangeState(State.Biting);
                }
                break;
            }
            case State.Biting:
            {
                if (_stateElapsedTime >= _biteLimitTime)
                {
                    LogManager.Log("[SpaceFishing] Panel: 입질 놓침");
                    ChangeState(State.Retrieving);
                }
                break;
            }
            case State.Timing:
            {
                _timingLineRatio = Mathf.PingPong(_stateElapsedTime * _timingLineSpeed, MaxRatio);
                _timingGauge.SetLine(_timingLineRatio);
                break;
            }
            case State.TimingResult:
            {
                if (_stateElapsedTime >= _timingResultShowTime)
                {
                    ChangeState(_isTimingSuccess ? State.Reeling : State.Retrieving);
                }
                break;
            }
            case State.Reeling:
            {
                _reelRatio = Mathf.Max(0f, _reelRatio - _reelDecayPerSecond * _targetShadow.ItemData.ReelingSpeedRatio * Time.deltaTime);
                _reelGauge.normalizedValue = _reelRatio;
                if (_reelRatio <= 0f || _stateElapsedTime >= _reelLimitTime)
                {
                    LogManager.Log("[SpaceFishing] Panel: 릴링 실패");
                    ChangeState(State.Retrieving);
                }
                break;
            }
            case State.Catching:
            {
                if (_stateElapsedTime >= _catchJumpDuration + _catchShowTime)
                {
                    ShowReward(_catchReward.Id, _catchReward.Quantity);
                    ChangeState(State.Idle);
                }
                break;
            }
        }
    }

    private void FindTargetShadow()
    {
        var nearestDistance = float.MaxValue;
        foreach (var shadow in _shadows)
        {
            if (!shadow.TryGetNoticeDistance(_fishingFloatRectTransform.position, out var distance)) continue;
            if (distance >= nearestDistance) continue;

            nearestDistance = distance;
            _targetShadow = shadow;
        }

        if (_targetShadow == null) return;
        _targetShadow.StartApproach(_fishingFloatRectTransform, _biteWaitTime);
    }

    private void UpdateInput()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (_state is not State.Idle) return;
            FinishFishing();
        }
        else if (Input.GetKeyDown(KeyCode.Space))
        {
            OnSpaceKeyDown();
        }
        else if (Input.GetKeyDown(KeyCode.F))
        {
            if (_state is State.Idle or State.Retrieving or State.Catching) return;
            LogManager.Log("[SpaceFishing] Panel: 낚시 취소");
            ChangeState(_state is State.Casting ? State.Idle : State.Retrieving);
        }
        else if (_state is State.Casting && !Input.GetKey(KeyCode.Space))
        {
            ChangeState(State.Throwing);
        }
    }

    private void OnSpaceKeyDown()
    {
        switch (_state)
        {
            case State.Idle:
            {
                if (!UserData.Instance.HasEnoughUserHp(GameSetting.Instance.SpaceFishingCastHp)) return;
                ChangeState(State.Casting);
                break;
            }
            case State.Biting:
            {
                ChangeState(State.Timing);
                break;
            }
            case State.Timing:
            {
                _isTimingSuccess = _timingGauge.IsLineInZone();
                LogManager.Log($"[SpaceFishing] Panel: 판정 {(_isTimingSuccess ? "성공" : "실패")} line={_timingLineRatio:0.##}");
                ChangeState(State.TimingResult);
                break;
            }
            case State.Reeling:
            {
                _reelRatio = Mathf.Min(MaxRatio, _reelRatio + _reelAmountPerPress);
                _reelGauge.normalizedValue = _reelRatio;
                if (_reelRatio >= MaxRatio)
                {
                    var itemData = _targetShadow.ItemData;
                    var itemCount = Random.Range(itemData.CountMin, itemData.CountMax + 1);
                    UserData.Instance.AddReward(itemData.ProductItemId, itemCount);
                    AddReward(itemData.ProductItemId, itemCount);
                    LogManager.Log($"[SpaceFishing] Panel: 낚시 성공 (id={itemData.ProductItemId}, count={itemCount})");
                    _targetShadow.Hide();
                    _targetShadow = null;
                    ChangeState(State.Catching);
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
        GlobalManager.Instance.IsSpaceFishingPlaying = true;
        GameTimeManager.Instance.OnEndDay -= FinishFishing;
        GameTimeManager.Instance.OnEndDay += FinishFishing;
        _infoObject.SetActive(true);
        _caughtCount = 0;
        _rewards.Clear();
        foreach (var thumbnail in _rewardThumbnails)
        {
            thumbnail.gameObject.SetActive(false);
        }
        _moreRewardButton.SetActive(false);
        ChangeState(State.Idle);
        _player.RefreshSkin();
        foreach (var shadow in _shadows)
        {
            shadow.Hide();
        }
    }

    protected override void OnHide()
    {
        GlobalManager.Instance.IsMinigamePlaying = false;
        GlobalManager.Instance.IsSpaceFishingPlaying = false;
        GameTimeManager.Instance.OnEndDay -= FinishFishing;
        ChangeState(State.Idle);
    }

    private void FinishFishing()
    {
        if (PopupManager.Instance.ContainsPopup(PopupManager.Type.SpaceFishingResult)) return;

        ChangeState(State.Idle);
        if (_rewards.Count == 0)
        {
            HidePanel();
            return;
        }

        var parameter = new SpaceFishingResultPopupParameter { Rewards = _rewards };
        var popup = PopupManager.Instance.ShowPopup(PopupManager.Type.SpaceFishingResult, parameter);
        popup.SetOnHideAction(HidePanel);
    }

    private void AddReward(int itemId, int quantity)
    {
        _catchReward = (itemId, quantity);

        var rewardIndex = _rewards.FindIndex(reward => reward.Id == itemId);
        if (rewardIndex < 0)
        {
            _rewards.Add((itemId, quantity));
        }
        else
        {
            _rewards[rewardIndex] = (itemId, _rewards.GetAt(rewardIndex).Quantity + quantity);
        }
    }

    private void ShowReward(int itemId, int quantity)
    {
        _caughtCount++;

        if (_caughtCount <= _rewardThumbnails.Length)
        {
            var thumbnail = _rewardThumbnails.GetAt(_caughtCount - 1);
            thumbnail.SetData(itemId, quantity);
            thumbnail.gameObject.SetActive(true);
            return;
        }

        var moreCount = _caughtCount - _rewardThumbnails.Length;
        _moreRewardCount.SetText(moreCount > MaxMoreRewardCount ? $"{MaxMoreRewardCount}+" : moreCount.ToString());
        _moreRewardButton.SetActive(true);
    }

    private void ChangeState(State state)
    {
        _state = state;
        _stateElapsedTime = 0f;
        _player.StopMove();

        _castGauge.gameObject.SetActive(_state is State.Casting);
        _timingGauge.gameObject.SetActive(_state is State.Timing or State.TimingResult);
        _reelGauge.gameObject.SetActive(_state is State.Reeling);
        _catchThumbnail.gameObject.SetActive(_state is State.Catching);

        var isFishingFloatVisible = _state is not (State.Idle or State.Casting);
        _fishingFloatRectTransform.gameObject.SetActive(isFishingFloatVisible);
        _fishingLine.gameObject.SetActive(isFishingFloatVisible);

        if (_state is State.Idle or State.Retrieving && _targetShadow != null)
        {
            _targetShadow.ReturnToSwim();
            _targetShadow = null;
        }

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
                _fishingLine.SetBendRatio(_lineThrowBendRatio);
                DOTween.Kill(_fishingFloatRectTransform);
                _fishingFloatRectTransform.position = _player.transform.position;
                var castDistance = Mathf.Lerp(_castMinDistance, _castMaxDistance, _castRatio);
                var targetPosition = _fishingFloatRectTransform.anchoredPosition + _player.LookDirection * castDistance;
                _fishingFloatRectTransform.position = _rodTipPoint.position;
                _fishingFloatRectTransform.DOJumpAnchorPos(targetPosition, _throwJumpPower, JumpCount, _throwDuration)
                    .OnComplete(() =>
                    {
                        if (_castArea.OverlapPoint(_fishingFloatRectTransform.position))
                        {
                            UserData.Instance.TryUseUserHp(GameSetting.Instance.SpaceFishingCastHp);
                            ChangeState(State.Waiting);
                        }
                        else
                        {
                            LogManager.Log("[SpaceFishing] Panel: 찌 던지기 실패 (낚시 영역 밖)");
                            ChangeState(State.ThrowFailed);
                        }
                    });
                break;
            }
            case State.ThrowFailed:
            {
                _fishingLine.PlayBendRatio(-_lineSagRatio, _lineBendDuration);
                break;
            }
            case State.Waiting:
            {
                _fishingLine.PlayBendRatio(-_lineSagRatio, _lineBendDuration);
                _fishingFloatRectTransform.DOAnchorPosY(_fishingFloatRectTransform.anchoredPosition.y + _waveHeight, _waveDuration)
                    .SetEase(Ease.InOutSine)
                    .SetLoops(InfiniteLoops, LoopType.Yoyo);
                break;
            }
            case State.Timing:
            {
                _targetShadow.HideExclamation();
                _timingLineRatio = 0f;
                _timingGauge.SetRandomZone(_targetShadow.ItemData.TimingGaugeMin, _targetShadow.ItemData.TimingGaugeMax);
                _timingGauge.SetLine(_timingLineRatio);
                break;
            }
            case State.Reeling:
            {
                _fishingLine.PlayBendRatio(0f, _lineBendDuration);
                _reelRatio = _reelStartRatio;
                _reelGauge.normalizedValue = _reelRatio;
                break;
            }
            case State.Catching:
            {
                _catchThumbnail.SetData(_catchReward.Id, _catchReward.Quantity);
                _fishingLine.PlayBendRatio(0f, _catchJumpDuration);
                DOTween.Kill(_fishingFloatRectTransform);
                var hangPosition = _fishingFloatRectTransform.parent.InverseTransformPoint(_rodTipPoint.position) + Vector3.down * _catchHangLength;
                _fishingFloatRectTransform.DOLocalJump(hangPosition, _catchJumpPower, JumpCount, _catchJumpDuration);
                break;
            }
            case State.Retrieving:
            {
                _fishingLine.PlayBendRatio(0f, _retrieveDuration);
                DOTween.Kill(_fishingFloatRectTransform);
                _fishingFloatRectTransform.DOMove(_rodTipPoint.position, _retrieveDuration)
                    .SetEase(Ease.InQuad)
                    .OnComplete(() => ChangeState(State.Idle));
                break;
            }
        }
    }

    public void OnInfoButtonClick()
    {
        _infoObject.SetActive(!_infoObject.activeSelf);
    }

    public void OnMoreRewardButtonClick()
    {
        var parameter = new SpaceFishingResultPopupParameter { Rewards = _rewards };
        PopupManager.Instance.ShowPopup(PopupManager.Type.SpaceFishingReward, parameter);
    }
}