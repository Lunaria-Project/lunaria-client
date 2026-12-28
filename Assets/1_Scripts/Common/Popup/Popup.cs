using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

public interface IPopupParameter { }
public struct PopupEmptyParameter : IPopupParameter { }

public abstract class PopupBase : MonoBehaviour
{
    public enum PopupBackground
    {
        None,
        Dim0,
        Dim25,
        Dim50,
        Dim75,
        Dim90,
    }

    [SerializeField] private bool _hideOnEscapeKey = false;
    [SerializeField] private bool _pauseTime = true;
    [SerializeField] private PopupBackground _popupBackground = PopupBackground.Dim0;

    public PopupManager.Type PopupType { get; private set; }
    public PopupBackground Background => _popupBackground;

    private UniTaskCompletionSource _hideTaskCompletionSource = null;
    private Action _onHideAction = null;

    public void SetOnHideAction(Action onHideAction)
    {
        _onHideAction = onHideAction;
    }

    public UniTask GetTask()
    {
        if (_hideTaskCompletionSource == null) return UniTask.CompletedTask;
        return _hideTaskCompletionSource.Task;
    }

    public virtual void OnHideButtonClick()
    {
        if (PopupManager.Instance == null) return;
        PopupManager.Instance.HideCurrentPopup(PopupType).Forget();
    }

    public virtual bool HideWithEscapeKey()
    {
        return _hideOnEscapeKey;
    }

    protected virtual bool OnHideByEscapeKey()
    {
        return true;
    }

    protected virtual void OnKeyInput() { }

    protected abstract void OnShowInternal(object parameterObject);

    protected abstract void OnHideInternal();

    internal bool OnHideByEscapeKeyInternal()
    {
        return OnHideByEscapeKey();
    }

    internal void OnKeyInputInternal()
    {
        OnKeyInput();
    }

    internal void ShowInternal(PopupManager.Type type, object parameterObject)
    {
        PopupType = type;
        _hideTaskCompletionSource = new UniTaskCompletionSource();
        if (_pauseTime)
        {
            GameTimeManager.Instance.Pause(this);
        }
        OnShowInternal(parameterObject);
    }

    internal void HideInternal()
    {
        OnHideInternal();
        GameTimeManager.Instance.Resume(this);
        TaskUtil.SetResult(ref _hideTaskCompletionSource);
        _onHideAction?.Invoke();
        _onHideAction = null;
    }
}

public abstract class Popup<TPopupParameter> : PopupBase where TPopupParameter : IPopupParameter
{
    protected abstract void OnShow(TPopupParameter parameter);
    protected abstract void OnHide();

    protected override void OnShowInternal(object parameterObject)
    {
        if (parameterObject == null)
        {
            OnShow(default);
            return;
        }

        if (parameterObject is not TPopupParameter parameter)
        {
            Debug.LogError($"Popup parameter type mismatch. Expected: {typeof(TPopupParameter).Name}, Actual: {parameterObject.GetType().Name}");
            return;
        }

        OnShow(parameter);
    }

    protected override void OnHideInternal()
    {
        OnHide();
    }
}

public abstract class EmptyParamPopup : Popup<PopupEmptyParameter>
{
    protected override sealed void OnShow(PopupEmptyParameter parameter)
    {
        OnShow();
    }

    protected abstract void OnShow();
}