using System.Collections.Generic;
using Lunaria;
using UnityEngine;

public class OptionPopup : EmptyParamPopup
{
    private enum ScreenModeTab
    {
        FullScreen,
        Windowed,
    }

    [SerializeField] private TabGroup _screenModeTabGroup;
    [SerializeField] private TabGroup _languageTabGroup;

    [Header("Window Size")]
    [SerializeField] private GameObject _windowSizeBlock;
    [SerializeField] private Text _windowSizeText;
    [SerializeField] private GameObject _previousWindowSizeButton;
    [SerializeField] private GameObject _nextWindowSizeButton;

    private List<Vector2Int> _windowSizes;
    private int _windowSizeIndex;

    protected void Awake()
    {
        _screenModeTabGroup.SetTabChangedAction(OnScreenModeTabChanged);
        _languageTabGroup.SetTabChangedAction(OnLanguageTabChanged);
    }

    protected override void OnShow()
    {
        _windowSizes = ScreenUtil.GetAvailableWindowSizes();
        _windowSizeIndex = ScreenUtil.GetSavedWindowSizeIndex(_windowSizes);
        RefreshWindowSize();

        var screenModeTab = ScreenUtil.IsWindowed ? ScreenModeTab.Windowed : ScreenModeTab.FullScreen;
        _screenModeTabGroup.Init((int)screenModeTab);
        _languageTabGroup.Init((int)GameData.Instance.CurrentLocalType);
    }

    protected override void OnHide() { }

    private void OnScreenModeTabChanged(int index)
    {
        var isWindowed = (ScreenModeTab)index is ScreenModeTab.Windowed;
        _windowSizeBlock.SetActive(isWindowed);
        // 팝업을 열 때도 호출되므로 이미 적용된 모드는 건너뛴다
        if (ScreenUtil.IsWindowed == isWindowed) return;

        if (isWindowed)
        {
            ScreenUtil.SetWindowed(_windowSizes.GetAt(_windowSizeIndex));
        }
        else
        {
            ScreenUtil.SetFullScreen();
        }
    }

    private void RefreshWindowSize()
    {
        var size = _windowSizes.GetAt(_windowSizeIndex);
        _windowSizeText.SetText($"{size.x} x {size.y}");
        _previousWindowSizeButton.SetActive(_windowSizeIndex > 0);
        _nextWindowSizeButton.SetActive(_windowSizeIndex < _windowSizes.Count - 1);
    }

    private void ChangeWindowSize(int index)
    {
        if (index < 0 || index >= _windowSizes.Count) return;

        _windowSizeIndex = index;
        RefreshWindowSize();
        ScreenUtil.SetWindowed(_windowSizes.GetAt(_windowSizeIndex));
    }

    private void OnLanguageTabChanged(int index)
    {
        GameData.Instance.SetLocalType((GameData.LocalType)index);
    }

    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void OnPreviousWindowSizeButtonClick()
    {
        ChangeWindowSize(_windowSizeIndex - 1);
    }

    public void OnNextWindowSizeButtonClick()
    {
        ChangeWindowSize(_windowSizeIndex + 1);
    }

    public void OnTitleButtonClick()
    {
        var parameter = new SystemTwoButtonParameter
        {
            Description = "타이틀로 나갈까요?\n오늘 진행한 내용은 저장되지 않습니다.", // TODO: 로컬키로 교체
            ConfirmButtonText = LocalizationKey.ConfirmButton,
            CancelButtonText = LocalizationKey.CancelButton,
            OnConfirm = GlobalManager.Instance.GoToTitle,
        };
        PopupManager.Instance.ShowPopup(PopupManager.Type.SystemButton, parameter);
    }

    public void OnQuitButtonClick()
    {
        var parameter = new SystemTwoButtonParameter
        {
            Description = "게임을 종료할까요?\n오늘 진행한 내용은 저장되지 않습니다.", // TODO: 로컬키로 교체
            ConfirmButtonText = LocalizationKey.ConfirmButton,
            CancelButtonText = LocalizationKey.CancelButton,
            OnConfirm = QuitGame,
        };
        PopupManager.Instance.ShowPopup(PopupManager.Type.SystemButton, parameter);
    }
}
