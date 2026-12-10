using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Lunaria
{
    public partial class Button
    {
        private static readonly Vector3 PressedScaleMultiplier = new Vector3(1.2f, 0.94f, 1f);
        private const float PressDuration = 0.06f;
        private const float ReleaseDuration = 0.12f;
        private const float ReleaseOvershoot = 1.7f;

        private Vector3 _pressRestingScale;
        private int? _pressPointerId;
        private Tween _pressTween;
        private TweenCallback _clearPressTween;

        private void PressDown(PointerEventData eventData)
        {
            if (eventData.button is not PointerEventData.InputButton.Left) return;
            if (_pressPointerId.HasValue) return;
            if (!IsActive() || !IsInteractable()) return;

            // 릴리즈 트윈 도중 다시 눌리면 원래 스케일을 재사용해야 누적 왜곡이 없음
            if (_pressTween == null)
            {
                _pressRestingScale = transform.localScale;
            }

            _pressPointerId = eventData.pointerId;
            AnimatePressScale(Vector3.Scale(_pressRestingScale, PressedScaleMultiplier), PressDuration, Ease.OutQuad, 0f);
        }

        private void PressUp(PointerEventData eventData)
        {
            if (eventData.button is not PointerEventData.InputButton.Left) return;
            if (_pressPointerId != eventData.pointerId) return;

            PressCancel();
        }

        private void PressCancel()
        {
            if (!_pressPointerId.HasValue) return;

            _pressPointerId = null;
            AnimatePressScale(_pressRestingScale, ReleaseDuration, Ease.OutBack, ReleaseOvershoot);
        }

        private void PressReset()
        {
            // 풀링된 UI가 원래 스케일로 다시 열리도록 즉시 복구
            if (_pressPointerId.HasValue || _pressTween != null)
            {
                transform.localScale = _pressRestingScale;
            }

            _pressPointerId = null;
            _pressTween?.Kill();
        }

        private void AnimatePressScale(Vector3 scale, float duration, Ease ease, float overshoot)
        {
            // 진행 중인 트윈을 끊고 현재 스케일에서 재시작
            _pressTween?.Kill();

            if (transform.localScale == scale) return;

            // timeScale 0에서도 반응하도록 독립 업데이트
            _pressTween = transform.DOScale(scale, duration)
                .SetEase(ease, overshoot)
                .SetUpdate(true)
                .OnKill(_clearPressTween);
        }

        private void ClearPressTween()
        {
            _pressTween = null;
        }
    }
}
