using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Lunaria
{
    public class DragArea : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IBeginDragHandler, IDragHandler
    {
        [SerializeField] private RectTransform _rectTransform;

        private Action _onPointerDownAction;
        private Action _onPointerUpAction;
        private Action<Vector2> _onDragInsideAction;

        public void SetPointerAction(Action onPointerDownAction, Action onPointerUpAction)
        {
            _onPointerDownAction = onPointerDownAction;
            _onPointerUpAction = onPointerUpAction;
        }

        public void SetDragInsideAction(Action<Vector2> onDragInsideAction)
        {
            _onDragInsideAction = onDragInsideAction;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _onPointerDownAction?.Invoke();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _onPointerUpAction?.Invoke();
        }

        public void OnBeginDrag(PointerEventData eventData) { }

        public void OnDrag(PointerEventData eventData)
        {
            if (!RectTransformUtility.RectangleContainsScreenPoint(_rectTransform, eventData.position, eventData.pressEventCamera)) return;
            _onDragInsideAction?.Invoke(eventData.delta);
        }
    }
}
