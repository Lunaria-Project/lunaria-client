using System;
using Lunaria;
using UnityEngine;

public abstract class SystemButtonPopupParameter : IPopupParameter
{
    public string Description { get; init; }
    public LocalKey ConfirmButtonText { get; init; }
    public Action OnConfirm { get; init; }
}

public class SystemOneButtonParameter : SystemButtonPopupParameter { }

public class SystemTwoButtonParameter : SystemButtonPopupParameter
{
    public LocalKey CancelButtonText { get; init; }
    public Action OnCancel { get; init; }
}

public class SystemButtonPopup : Popup<SystemButtonPopupParameter>
{
    [SerializeField] private Text _descriptionText;
    [SerializeField] private Text _confirmButtonText;
    [SerializeField] private Text _cancelButtonText;
    [SerializeField] private GameObject _cancelButton;

    private Action _onConfirm;
    private Action _onCancel;
    private bool _hasCancelButton;

    protected override void OnShow(SystemButtonPopupParameter parameter)
    {
        _descriptionText.SetText(parameter.Description);
        _confirmButtonText.SetText(parameter.ConfirmButtonText);
        _onConfirm = parameter.OnConfirm;

        switch (parameter)
        {
            case SystemOneButtonParameter:
            {
                _hasCancelButton = false;
                _cancelButton.SetActive(false);
                break;
            }
            case SystemTwoButtonParameter twoButton:
            {
                _hasCancelButton = true;
                _cancelButton.SetActive(true);
                _cancelButtonText.SetText(twoButton.CancelButtonText);
                _onCancel = twoButton.OnCancel;
                break;
            }
        }
    }

    protected override void OnHide() { }

    protected override bool OnHideByEscapeKey()
    {
        var onEscape = _hasCancelButton ? _onCancel : _onConfirm;
        onEscape?.Invoke();
        return true;
    }

    protected override void OnKeyInput()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            OnConfirmButtonClick();
        }
    }

    public void OnConfirmButtonClick()
    {
        _onConfirm?.Invoke();
        OnHideButtonClick();
    }

    public void OnCancelButtonClick()
    {
        _onCancel?.Invoke();
        OnHideButtonClick();
    }
}