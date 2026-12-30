using DG.Tweening;
using Generated;
using UnityEngine;

public class SpaceFishingShadow : MonoBehaviour
{
    private enum State
    {
        Hidden, // 사라진 뒤 다시 나타나기를 기다리기
        Swimming, // 낚시 영역을 떠다니기
        Approaching, // 찌로 다가가기
        Circling, // 찌 주변을 맴돌기
        Touching, // 찌를 건드리러 가기
        Biting, // 찌를 문 상태
    }

    [SerializeField] private PolygonCollider2D _swimArea;
    [SerializeField] private GameObject _bodyObject;
    [SerializeField] private RectTransform _bubbleRectTransform;
    [SerializeField] private GameObject _exclamationObject;

    [Header("Appear")]
    [SerializeField] private float _appearMinWaitTime = 1f;
    [SerializeField] private float _appearMaxWaitTime = 5f;
    [SerializeField] private float _stayTime = 10f;
    [SerializeField] private float _blinkTime = 2f;
    [SerializeField] private float _blinkInterval = 0.15f;

    [Header("Swim")]
    [SerializeField] private float _swimSpeed = 40f;

    [Header("Approach")]
    [SerializeField] private float _noticeRadius = 200f;
    [SerializeField] private float _approachSpeed = 120f;

    [Header("Touch")]
    [SerializeField] private float _circleRadius = 60f;
    [SerializeField] private float _circleAngleSpeed = 120f;
    [SerializeField] private float _touchSpeed = 300f;
    [SerializeField] private float _touchMinInterval = 0.6f;
    [SerializeField] private float _touchMaxInterval = 1.4f;
    [SerializeField] private int _minTouchCount = 2;
    [SerializeField] private int _maxTouchCount = 5;

    [Header("Bubble")]
    [SerializeField] private int _bubbleStartTouchCount = 3;
    [SerializeField] private float _bubbleRiseHeight = 50f;
    [SerializeField] private float _bubbleDuration = 0.6f;

    private const int RandomPointTryCount = 30;
    private const int BlinkPhaseCount = 2;
    private const float MinFlipDistance = 0.01f;
    private const float Half = 0.5f;
    private const float FullAngle = 360f;
    private const float DetourAngleStep = 15f;
    private const float DetourMaxAngle = 90f;
    private const float TouchPositionSearchStep = 5f;
    private const float CircleRadiusShrinkRatio = 0.1f;

    private State _state = State.Hidden;
    private float _appearTimer;
    private float _stayTimer;
    private bool _hasSwimTarget;
    private Vector2 _swimTargetPosition;
    private Vector2 _touchPosition;
    private float _biteWaitTime;
    private float _noticeElapsedTime;
    private float _circleAngle;
    private float _touchTimer;
    private int _touchCount;
    private bool _isRealBite;

    public SpaceFishingItemData ItemData { get; private set; }
    public bool IsBiting => _state is State.Biting;

    protected void OnDisable()
    {
        DOTween.Kill(_bubbleRectTransform);
        _bubbleRectTransform.gameObject.SetActive(false);
    }

    public bool TryGetNoticeDistance(Vector3 floatWorldPosition, out float distance)
    {
        distance = Vector2.Distance(transform.localPosition, transform.parent.InverseTransformPoint(floatWorldPosition));
        return _state is State.Swimming && distance <= _noticeRadius;
    }

    public void StartApproach(Transform floatTransform, float biteWaitTime)
    {
        _touchPosition = GetNearestSwimPosition(transform.parent.InverseTransformPoint(floatTransform.position));
        _biteWaitTime = biteWaitTime;
        _noticeElapsedTime = 0f;
        _touchCount = 0;
        _bodyObject.SetActive(true);
        _state = State.Approaching;
    }

    public void ReturnToSwim()
    {
        HideExclamation();
        _hasSwimTarget = false;
        _state = State.Swimming;
    }

    public void Hide()
    {
        HideExclamation();
        _appearTimer = Random.Range(_appearMinWaitTime, _appearMaxWaitTime);
        _state = State.Hidden;
        gameObject.SetActive(false);
    }

    public void HideExclamation()
    {
        _exclamationObject.SetActive(false);
    }

    public void UpdateMove(float dt)
    {
        _noticeElapsedTime += dt;

        switch (_state)
        {
            case State.Hidden:
            {
                _appearTimer -= dt;
                if (_appearTimer > 0f) return;

                ItemData = GameData.Instance.GetRandomSpaceFishingItemData();
                if (!TryGetRandomSwimPosition(out var appearPosition)) return;

                transform.localPosition = appearPosition;
                _stayTimer = _stayTime;
                _bodyObject.transform.localScale = new Vector3(ItemData.ShadowSize, ItemData.ShadowSize, 1f);
                _bodyObject.SetActive(true);
                gameObject.SetActive(true);
                ReturnToSwim();
                break;
            }
            case State.Swimming:
            {
                _stayTimer -= dt;
                if (_stayTimer <= 0f)
                {
                    Hide();
                    return;
                }

                var isBlinkOff = _stayTimer <= _blinkTime && Mathf.Repeat(_stayTimer, _blinkInterval * BlinkPhaseCount) < _blinkInterval;
                _bodyObject.SetActive(!isBlinkOff);
                UpdateSwim(dt);
                break;
            }
            case State.Approaching:
            {
                if (!MoveTowards(_touchPosition, _approachSpeed * dt, _circleRadius)) return;

                var offset = (Vector2)transform.localPosition - _touchPosition;
                _circleAngle = Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg;
                StartCircling();
                break;
            }
            case State.Circling:
            {
                _circleAngle += _circleAngleSpeed * dt;
                Vector2 circleOffset = Quaternion.Euler(0f, 0f, _circleAngle) * Vector2.right * _circleRadius;
                var radiusRatio = 1f;
                while (radiusRatio > 0f && !IsInSwimArea(_touchPosition + circleOffset * radiusRatio))
                {
                    radiusRatio -= CircleRadiusShrinkRatio;
                }
                MoveTowards(_touchPosition + circleOffset * Mathf.Max(0f, radiusRatio), _touchSpeed * dt);

                _touchTimer -= dt;
                if (_touchTimer > 0f) return;
                _isRealBite = _touchCount >= _maxTouchCount || (_touchCount >= _minTouchCount && _noticeElapsedTime >= _biteWaitTime);
                _state = State.Touching;
                break;
            }
            case State.Touching:
            {
                if (!MoveTowards(_touchPosition, _touchSpeed * dt)) return;

                if (_isRealBite)
                {
                    _exclamationObject.SetActive(true);
                    _state = State.Biting;
                    return;
                }

                _touchCount++;
                if (_touchCount >= _bubbleStartTouchCount)
                {
                    PlayBubble();
                }
                StartCircling();
                break;
            }
        }
    }

    private void UpdateSwim(float dt)
    {
        if (!_hasSwimTarget)
        {
            _hasSwimTarget = TryGetRandomSwimPosition(out _swimTargetPosition);
            return;
        }

        // 목표까지 직선으로 가다가 낚시 영역을 벗어나게 되면 목표를 다시 정한다
        var nextPosition = Vector2.MoveTowards(transform.localPosition, _swimTargetPosition, _swimSpeed * dt);
        if (!IsInSwimArea(nextPosition))
        {
            _hasSwimTarget = false;
            return;
        }

        RefreshBodyDirection(nextPosition);
        transform.localPosition = nextPosition;
        _hasSwimTarget = nextPosition != _swimTargetPosition;
    }

    private void StartCircling()
    {
        _touchTimer = Random.Range(_touchMinInterval, _touchMaxInterval);
        _state = State.Circling;
    }

    private void PlayBubble()
    {
        DOTween.Kill(_bubbleRectTransform);
        _bubbleRectTransform.anchoredPosition = Vector2.zero;
        _bubbleRectTransform.gameObject.SetActive(true);
        _bubbleRectTransform.DOAnchorPosY(_bubbleRiseHeight, _bubbleDuration)
            .OnComplete(() => _bubbleRectTransform.gameObject.SetActive(false));
    }

    private bool MoveTowards(Vector2 targetPosition, float maxDistance, float stopDistance = 0f)
    {
        var nextPosition = GetNextPosition(targetPosition, maxDistance);
        RefreshBodyDirection(nextPosition);
        transform.localPosition = nextPosition;
        return Vector2.Distance(nextPosition, targetPosition) <= stopDistance;
    }

    private Vector2 GetNextPosition(Vector2 targetPosition, float maxDistance)
    {
        Vector2 currentPosition = transform.localPosition;
        var step = Vector2.MoveTowards(currentPosition, targetPosition, maxDistance) - currentPosition;
        if (IsInSwimArea(currentPosition + step)) return currentPosition + step;

        for (var angle = DetourAngleStep; angle <= DetourMaxAngle; angle += DetourAngleStep)
        {
            var leftPosition = currentPosition + (Vector2)(Quaternion.Euler(0f, 0f, angle) * step);
            if (IsInSwimArea(leftPosition)) return leftPosition;

            var rightPosition = currentPosition + (Vector2)(Quaternion.Euler(0f, 0f, -angle) * step);
            if (IsInSwimArea(rightPosition)) return rightPosition;
        }

        return currentPosition;
    }

    private void RefreshBodyDirection(Vector2 nextPosition)
    {
        var moveX = nextPosition.x - transform.localPosition.x;
        if (Mathf.Abs(moveX) < MinFlipDistance) return;
        _bodyObject.transform.localScale = new Vector3(Mathf.Sign(moveX) * ItemData.ShadowSize, ItemData.ShadowSize, 1f);
    }

    private Vector2 GetNearestSwimPosition(Vector2 localPosition)
    {
        if (IsInSwimArea(localPosition)) return localPosition;

        for (var radius = TouchPositionSearchStep; radius <= _noticeRadius; radius += TouchPositionSearchStep)
        {
            for (var angle = 0f; angle < FullAngle; angle += DetourAngleStep)
            {
                var position = localPosition + (Vector2)(Quaternion.Euler(0f, 0f, angle) * Vector2.right * radius);
                if (IsInSwimArea(position)) return position;
            }
        }

        return transform.localPosition;
    }

    private bool IsInSwimArea(Vector2 localPosition)
    {
        var bodyHalfSize = ((RectTransform)_bodyObject.transform).rect.size * (ItemData.ShadowSize * Half);
        return IsPointInSwimArea(localPosition + bodyHalfSize)
               && IsPointInSwimArea(localPosition - bodyHalfSize)
               && IsPointInSwimArea(localPosition + new Vector2(bodyHalfSize.x, -bodyHalfSize.y))
               && IsPointInSwimArea(localPosition + new Vector2(-bodyHalfSize.x, bodyHalfSize.y));
    }

    private bool IsPointInSwimArea(Vector2 localPosition)
    {
        return _swimArea.OverlapPoint(transform.parent.TransformPoint(localPosition));
    }

    private bool TryGetRandomSwimPosition(out Vector2 localPosition)
    {
        var bounds = _swimArea.bounds;
        for (var i = 0; i < RandomPointTryCount; i++)
        {
            var worldPosition = new Vector3(Random.Range(bounds.min.x, bounds.max.x), Random.Range(bounds.min.y, bounds.max.y), transform.position.z);
            localPosition = transform.parent.InverseTransformPoint(worldPosition);
            if (IsInSwimArea(localPosition)) return true;
        }

        localPosition = default;
        return false;
    }
}
