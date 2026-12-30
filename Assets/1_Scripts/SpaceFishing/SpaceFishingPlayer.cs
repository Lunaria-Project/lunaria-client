using Spine.Unity;
using UnityEngine;

public class SpaceFishingPlayer : MonoBehaviour
{
    [SerializeField] private SkeletonAnimation _skeletonAnimation;
    [SerializeField] private Transform _flipTransform;
    [SerializeField] private PolygonCollider2D _walkableArea;
    [SerializeField] private float _moveSpeed = 300f;
    [SerializeField] private float _diagonalKeepTime = 0.1f;

    private const string IdleAnimationName = "idle";
    private const string IdleBackAnimationName = "idle_back";
    private const string WalkAnimationName = "walking";
    private const string WalkBackAnimationName = "walking_back";
    private const int AnimationTrackIndex = 0;

    public Vector2 LookDirection { get; private set; } = Vector2.down;

    private bool _isFacingFront = true;
    private float _diagonalKeepTimer;
    private string _currentAnimationName;

    public void RefreshSkin()
    {
        PlayerSpineSkinUtil.ApplyArtifactSkin(_skeletonAnimation);
    }

    public void UpdateMove(float dt)
    {
        var moveDirection = Vector2.zero;
        if (Input.GetKey(KeyCode.W))
        {
            moveDirection += Vector2.up;
        }
        if (Input.GetKey(KeyCode.S))
        {
            moveDirection += Vector2.down;
        }
        if (Input.GetKey(KeyCode.A))
        {
            moveDirection += Vector2.left;
        }
        if (Input.GetKey(KeyCode.D))
        {
            moveDirection += Vector2.right;
        }

        if (moveDirection == Vector2.zero)
        {
            StopMove();
            return;
        }

        moveDirection.Normalize();

        // 대각선 이동 중 두 키를 조금 다르게 떼도 대각선 방향이 남도록, 한 키만 남으면 잠시 방향을 유지한다
        if (moveDirection.x != 0f && moveDirection.y != 0f)
        {
            LookDirection = moveDirection;
            _diagonalKeepTimer = _diagonalKeepTime;
        }
        else if (_diagonalKeepTimer > 0f && Vector2.Dot(moveDirection, LookDirection) > 0f)
        {
            _diagonalKeepTimer -= dt;
        }
        else
        {
            LookDirection = moveDirection;
            _diagonalKeepTimer = 0f;
        }

        if (moveDirection.x != 0f)
        {
            _flipTransform.localScale = new Vector3(Mathf.Sign(moveDirection.x), 1f, 1f);
        }
        if (moveDirection.y != 0f)
        {
            _isFacingFront = moveDirection.y < 0f;
        }

        var nextLocalPosition = transform.localPosition + (Vector3)(moveDirection * (_moveSpeed * dt));
        var nextPosition = transform.parent.TransformPoint(nextLocalPosition);
        var walkablePosition = _walkableArea.ClosestPoint(nextPosition);
        transform.position = new Vector3(walkablePosition.x, walkablePosition.y, nextPosition.z);

        PlayAnimation(_isFacingFront ? WalkAnimationName : WalkBackAnimationName);
    }

    public void StopMove()
    {
        _diagonalKeepTimer = 0f;
        PlayAnimation(_isFacingFront ? IdleAnimationName : IdleBackAnimationName);
    }

    private void PlayAnimation(string animationName)
    {
        if (_currentAnimationName == animationName) return;

        _currentAnimationName = animationName;
        _skeletonAnimation.AnimationState.SetAnimation(AnimationTrackIndex, animationName, true);
    }
}
