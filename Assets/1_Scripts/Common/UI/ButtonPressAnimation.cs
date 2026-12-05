using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Lunaria
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Selectable))]
    public sealed class ButtonPressAnimation : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private Vector3 pressedScaleMultiplier = new Vector3(1.2f, 0.94f, 1f);
        [SerializeField, Min(0f)] private float pressDuration = 0.06f;
        [SerializeField, Min(0f)] private float releaseDuration = 0.12f;
        [SerializeField, Min(0f), Tooltip("How far the release overshoots the resting scale. Zero disables overshoot.")]
        private float releaseOvershoot = 1.7f;

        private Selectable selectable;
        private Transform scaleTarget;
        private Vector3 restingScale;
        private int? activePointerId;
        private Coroutine interactabilityMonitor;
        private Tween scaleTween;
        private TweenCallback clearScaleTween;

        private void Awake()
        {
            selectable = GetComponent<Selectable>();
            scaleTarget = transform;
            clearScaleTween = ClearScaleTween;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left ||
                activePointerId.HasValue || !isActiveAndEnabled || !CanPress())
                return;

            // A press during the release tween must reuse the original scale to avoid cumulative distortion.
            if (scaleTween == null)
                restingScale = scaleTarget.localScale;

            activePointerId = eventData.pointerId;
            AnimateScale(Vector3.Scale(restingScale, pressedScaleMultiplier), pressDuration, Ease.OutQuad);
            interactabilityMonitor = StartCoroutine(MonitorInteractability());
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left &&
                activePointerId == eventData.pointerId)
                Release();
        }

        private IEnumerator MonitorInteractability()
        {
            // Selectable and parent CanvasGroups can disable input without disabling this component.
            // Check only while a pointer owns the press.
            do
            {
                yield return null;
            } while (CanPress());

            interactabilityMonitor = null;
            Release();
        }

        private bool CanPress()
        {
            return selectable.isActiveAndEnabled && selectable.IsInteractable();
        }

        private void Release()
        {
            StopMonitoring();
            activePointerId = null;
            AnimateScale(restingScale, releaseDuration, Ease.OutBack, releaseOvershoot);
        }

        private void StopMonitoring()
        {
            if (interactabilityMonitor == null)
                return;

            StopCoroutine(interactabilityMonitor);
            interactabilityMonitor = null;
        }

        private void AnimateScale(Vector3 scale, float duration, Ease ease, float overshoot = 0f)
        {
            // Retarget from the current scale when input reverses an in-flight tween.
            scaleTween?.Kill();

            if (duration <= 0f || scaleTarget.localScale == scale)
            {
                scaleTarget.localScale = scale;
                return;
            }

            // Independent updates keep this UI responsive when Time.timeScale is zero.
            scaleTween = scaleTarget.DOScale(scale, duration)
                .SetEase(ease, overshoot)
                .SetUpdate(true)
                .SetAutoKill(true)
                .OnKill(clearScaleTween);
        }

        private void ClearScaleTween()
        {
            scaleTween = null;
        }

        private void OnDisable()
        {
            // Restore the resting pose immediately so pooled UI reopens at its original scale.
            if (activePointerId.HasValue || scaleTween != null)
                scaleTarget.localScale = restingScale;

            StopMonitoring();
            activePointerId = null;
            scaleTween?.Kill();
        }
    }
}
