using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Lunaria;
using UnityEngine;

public partial class GlobalManager : SingletonMonoBehaviour<GlobalManager>
{
    [SerializeField] private Camera _globalCamara;
    [SerializeField] private GameObject _toastMessageObject;
    [SerializeField] private Image[] _toastMessageBackgrounds;
    [SerializeField] private Text _toastMessageText;

    public event Action OnApplicationPaused;
    public event Action OnApplicationResume;
    public event Action<bool> OnInventoryPopupShown;
    public bool IsMinigamePlaying;
    public bool IsSpaceFishingPlaying;

    private bool _isDayRunning;
    private ShopType _currentShopType;
    private readonly Color _transparentColor = new Color(1, 1, 1, 0);
    private const int DefaultCameraSize = 700;

    protected override void Awake()
    {
        base.Awake();
        GameTimeManager.Instance.OnIntervalChanged -= OnIntervalChanged;
        GameTimeManager.Instance.OnIntervalChanged += OnIntervalChanged;
        GameTimeManager.Instance.OnEndDay -= OnEndDay;
        GameTimeManager.Instance.OnEndDay += OnEndDay;
        UserData.Instance.OnFamiliarChanged -= OnFamiliarChanged;
        UserData.Instance.OnFamiliarChanged += OnFamiliarChanged;
        OnApplicationResume -= HideUserCursor;
        OnApplicationResume += HideUserCursor;
    }

    protected override void Start()
    {
        base.Start();
        _toastMessageObject.SetActive(false);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        DOTween.Kill(_toastMessageBackgrounds);
        OnApplicationResume -= HideUserCursor;
        if (UserData.HasInstance)
        {
            UserData.Instance.OnFamiliarChanged -= OnFamiliarChanged;
        }
    }

    protected override void Update()
    {
        base.Update();
        UpdateCursor();
        UpdateKey();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus)
        {
            OnApplicationResume?.Invoke();
        }
        else
        {
            OnApplicationPaused?.Invoke();
        }
    }

    private void OnApplicationPause(bool isPaused)
    {
        if (isPaused)
        {
            OnApplicationPaused?.Invoke();
        }
        else
        {
            OnApplicationResume?.Invoke();
        }
    }

    #region Day

    public void StartDay()
    {
        if (_isDayRunning)
        {
            LogManager.LogError("이미 게임을 진행중입니다.");
            return;
        }
        _isDayRunning = true;
        GameTimeManager.Instance.StartDay();
    }

    private void OnEndDay()
    {
        if (!_isDayRunning) return;
        _isDayRunning = false;
        LogManager.Log("하루 끝");
        ShowDailyReceiptAsync().Forget();
    }

    private async UniTask ShowDailyReceiptAsync()
    {
        while (!CanShowDailyReceipt())
        {
            await UniTask.NextFrame();
        }

        if (MapManager.Instance.CurrentMapType is not MapType.Myhome)
        {
            _isShortcutInvoking = true;
            try
            {
                ClearPreviousShortcut();
                await GoToMyhomeAsync(LoadingType.NormalNight);
            }
            finally
            {
                _isShortcutInvoking = false;
            }
        }

        var popup = PopupManager.Instance.ShowPopupWithEmptyParameter(PopupManager.Type.DailyReceipt);
        popup.SetOnHideAction(OnDailyReceiptHidden);
    }

    private bool CanShowDailyReceipt()
    {
        if (_isShortcutInvoking) return false;
        if (IsSpaceFishingPlaying) return false;
        //if (PopupManager.Instance.IsShownAnyPopup) return false;
        return true;
    }

    private void OnDailyReceiptHidden()
    {
        UserData.Instance.ClearDailyMinigameRecords();
        UserData.Instance.AddDay(GameTimeManager.Instance.IsFinishedByBed);
        UserData.Instance.Save();
        OnChangeMap(MapType.Myhome);
        StartDay();
        ShowToastMessage("저장되었습니다");
    }

    #endregion

    #region Title

    public void GoToTitle()
    {
        PopupManager.Instance.HideAllPopups().Forget();
        HideTooltip();

        _isDayRunning = false;
        GameTimeManager.Instance.Clear();
        ClearPreviousShortcut();

        SetCameraSize(1);
        ResetCamaraPosition();
        SetCursor(CursorType.DefaultEmpty);

        // 씬이 바뀌어도 남는 오브젝트라, 지우지 않으면 PlayScene을 다시 로드할 때 중복된다
        Destroy(MapManager.Instance.gameObject);
        PanelManager.Instance.ShowPanel(PanelManager.Type.TitleMain);
    }

    #endregion

    #region ToastMessage

    public void ShowToastMessage(string message, float showTimeSeconds = 0.8f)
    {
        foreach (var background in _toastMessageBackgrounds)
        {
            background.color = new Color(background.color.r, background.color.g, background.color.b, 0);
        }
        _toastMessageText.color = _transparentColor;

        _toastMessageObject.SetActive(true);
        _toastMessageText.SetText(message);

        DOTween.Kill(_toastMessageBackgrounds);
        var sequence = DOTween.Sequence().SetId(_toastMessageBackgrounds);
        sequence.Append(_toastMessageText.DOFade(1f, 0.2f));
        foreach (var background in _toastMessageBackgrounds)
        {
            sequence.Join(background.DOFade(0.78f, 0.2f));
        }

        sequence.AppendInterval(showTimeSeconds);
        sequence.Append(_toastMessageText.DOFade(0f, 0.2f));
        foreach (var background in _toastMessageBackgrounds)
        {
            sequence.Join(background.DOFade(0f, 0.2f));
        }

        sequence.OnComplete(() => { _toastMessageObject.SetActive(false); });
    }

    #endregion

    #region MapManager

    public bool CanPlayerMove()
    {
        if (CutsceneManager.Instance.IsPlaying) return false;
        if (GameTimeManager.Instance.IsPaused) return false;
        if (IsMinigamePlaying) return false;
        if (InputManager.Instance.IsBlocked) return false;
        return true;
    }

    public void OnChangeMap(MapType type)
    {
        MapManager.Instance.SetMap(type);
        SetDefaultCursor();
    }

    public void ShowSpellBookEffect()
    {
        var playerObject = MapManager.Instance.PlayerObject;
        if (playerObject == null) return;
        playerObject.ShowSpellBookEffect();
    }

    public void UpdateCameraPosition(Vector3 playerPosition)
    {
        var cameraTransform = _globalCamara.transform;
        cameraTransform.position = new Vector3(playerPosition.x, playerPosition.y, cameraTransform.position.z);
    }

    public bool TryGetMouseWorldPosition(RectTransform rectTransform, out Vector3 worldPosition)
    {
        return RectTransformUtility.ScreenPointToWorldPointInRectangle(rectTransform, Input.mousePosition, _globalCamara, out worldPosition);
    }

    private void SetCameraSize(float size)
    {
        _globalCamara.orthographicSize = DefaultCameraSize * size;
    }

    private void ResetCamaraPosition()
    {
        SetCamaraPosition(Vector2.zero);
    }

    private void SetCamaraPosition(Vector2 position)
    {
        var cameraTransform = _globalCamara.transform;
        cameraTransform.position = new Vector3(position.x, position.y, cameraTransform.position.z);
    }

    #endregion

    #region Shortcut

    private void OnIntervalChanged()
    {
        if (_currentShopType == ShopType.None) return;

        var shopInfoData = GameData.Instance.GetShopInfoDataByShopType(_currentShopType);
        var currentTime = GameTimeManager.Instance.CurrentGameTime;
        var currentHHMM = currentTime.Hours * 100 + currentTime.MinutesForUI;
        if (currentHHMM < shopInfoData.EndTime) return;

        var shortcutType = _currentShopType switch
        {
            ShopType.PowderShop      => ShortcutType.ShoppingSquareByPowderShop,
            ShopType.BlanketShop     => ShortcutType.ShoppingSquareByBlanketShop,
            ShopType.CottonCandyShop => ShortcutType.ShoppingSquareByCottonCandyShop,
            ShopType.Library         => ShortcutType.ShoppingSquareByLibrary,
            _                        => ShortcutType.ShoppingSquare,
        };

        GameTimeManager.Instance.Pause(this);
        var parameter = new SystemOneButtonParameter()
        {
            Description = LocalizationKey.ShopEndPopup_Description.Text(),
            ConfirmButtonText = LocalizationKey.ConfirmButton,
            OnConfirm = () =>
            {
                ShortcutInvoke(shortcutType).Forget();
                GameTimeManager.Instance.Resume(this);
            },
        };
        PopupManager.Instance.ShowPopup(PopupManager.Type.SystemButton, parameter);
    }

    private void ClearPreviousShortcut()
    {
        _currentShopType = ShopType.None;
    }

    #endregion

    #region Popup

    public bool CanShowOptionPopup()
    {
        if (!_isDayRunning) return false;
        if (IsMinigamePlaying) return false;
        if (_isShortcutInvoking) return false;
        if (CutsceneManager.Instance.IsPlaying) return false;
        return true;
    }

    public void NotifyInventoryPopupShown(bool isShown)
    {
        OnInventoryPopupShown?.Invoke(isShown);
    }

    #endregion
}