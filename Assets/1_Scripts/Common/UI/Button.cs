using UnityEngine;
using UnityEngine.EventSystems;

namespace Lunaria
{
    public enum ButtonAnimationType
    {
        None = 0,
        Press = 1,
    }

    public partial class Button : UnityEngine.UI.Button
    {
        [SerializeField] private ButtonAnimationType _animationType = ButtonAnimationType.None;

        protected override void Awake()
        {
            base.Awake();
            _clearPressTween = ClearPressTween;
        }

        public override void OnPointerDown(PointerEventData eventData)
        {
            base.OnPointerDown(eventData);

            switch (_animationType)
            {
                case ButtonAnimationType.Press:
                {
                    PressDown(eventData);
                    break;
                }
            }
        }

        public override void OnPointerUp(PointerEventData eventData)
        {
            base.OnPointerUp(eventData);

            // 눌림 상태가 없으면 내부에서 무시되므로 타입 분기 없이 호출
            PressUp(eventData);
        }

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            base.DoStateTransition(state, instant);

            // interactable=false, 상위 CanvasGroup 차단 시 Disabled로 전이됨
            if (state is SelectionState.Disabled)
            {
                PressCancel();
            }
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            PressReset();
        }
    }
}
