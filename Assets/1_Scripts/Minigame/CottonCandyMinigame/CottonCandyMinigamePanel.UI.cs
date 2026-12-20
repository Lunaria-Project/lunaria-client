using Lunaria;
using UnityEngine;

public partial class CottonCandyMinigamePanel
{
    private static readonly int ReadyStateHash = Animator.StringToHash("Ready");

    [SerializeField] private MinigameRemainTime _minigameRemainTime;
    [SerializeField] private Text _scoreText;
    [SerializeField] private CottonCandyOrderBlock currentOrderBlock;
    [SerializeField] private GameObject _colorObject;
    [SerializeField] private CottonCandyMakeButton[] _colorButtons;
    [SerializeField] private GameObject _shapeBlock;
    [SerializeField] private CottonCandyMakeButton[] _shapeButtons;
    [SerializeField] private CottonCandyBlock _cottonCandyBlock;
    [SerializeField] private CottonCandyMinigameCustomerBlock _customerBlock;
    [SerializeField] private CottonCandyMinigameConfig _config;
    [SerializeField] private Animator _readyAnimator;
    [SerializeField] private GameObject _coverObject;
    [SerializeField] private Text _coverText;

    private CottonCandyColor _selectedColor;
    private CottonCandyShape _selectedShape;

    protected void Awake()
    {
        _customerBlock.SetOnCurrentCustomerChangedAction(OnCurrentCustomerChanged);
        _cottonCandyBlock.SetOnTierAdvancedAction(DeselectColorButtons);
        _cottonCandyBlock.SetOnStateChangedAction(OnBlockStateChanged);
        foreach (var button in _colorButtons)
        {
            button.SetOnClickAction(OnColorButtonClick);
        }
        foreach (var button in _shapeButtons)
        {
            button.SetOnClickAction(OnShapeButtonClick);
        }
    }

    private void InitUI()
    {
        _minigameRemainTime.SetRemainTime(_remainTime, _minigameTime);
        SetScoreText();
        currentOrderBlock.Hide();
        DeselectAllButtons();
        _cottonCandyBlock.Init(_config);
        _customerBlock.Init(_config);
        _readyAnimator.Rebind();
        _readyAnimator.Update(0f);
    }

    private void PlayReadyAnimation()
    {
        _readyAnimator.Play(ReadyStateHash);
    }

    // Ready 클립 마지막 프레임의 Animation Event에서 호출
    public void OnReadyAnimationEnd()
    {
        _isInitialized = true;
    }

    private void SetScoreText()
    {
        _scoreText.SetText(_score.ToString());
    }

    private void OnCurrentCustomerChanged(CottonCandyCustomer customer)
    {
        if (customer == null)
        {
            currentOrderBlock.Hide();
            return;
        }
        var order = GenerateOrder();
        customer.SetOrder(order);
        currentOrderBlock.SetOrder(order);
        DeselectAllButtons();
        _cottonCandyBlock.SetOrder(order);
    }

    private void OnBlockStateChanged()
    {
        switch (_cottonCandyBlock.State)
        {
            case CottonCandyMakeState.BeforeOrder:
            {
                _colorObject.SetActive(false);
                _shapeBlock.SetActive(false);
                _coverObject.SetActive(true);
                _coverText.SetText(string.Empty);
                break;
            }
            case CottonCandyMakeState.SelectingColorShape:
            {
                var isLastTier = _cottonCandyBlock.IsLastTier;
                _colorObject.SetActive(true);
                _shapeBlock.SetActive(isLastTier);
                _coverObject.SetActive(true);
                _coverText.SetText(isLastTier ? LocalizationKey.CottonCandyMinigame_Step2 : LocalizationKey.CottonCandyMinigame_Step1);
                break;
            }
            case CottonCandyMakeState.Making:
            {
                _coverObject.SetActive(false);
                break;
            }
            case CottonCandyMakeState.Complete:
            {
                _coverObject.SetActive(true);
                _coverText.SetText(string.Empty);
                break;
            }
        }
    }

    private void DeselectAllButtons()
    {
        DeselectColorButtons();
        foreach (var button in _shapeButtons)
        {
            button.SetSelected(false);
        }
        _selectedShape = CottonCandyShape.None;
    }

    private void DeselectColorButtons()
    {
        foreach (var button in _colorButtons)
        {
            button.SetSelected(false);
        }
        _selectedColor = CottonCandyColor.None;
    }

    private void TryStartMaking()
    {
        if (_selectedColor == CottonCandyColor.None) return;

        var isLastTier = _cottonCandyBlock.IsLastTier;
        if (isLastTier && _selectedShape == CottonCandyShape.None) return;
        _cottonCandyBlock.StartMaking(_selectedColor, isLastTier ? _selectedShape : CottonCandyShape.Circle);
    }

    private void OnColorButtonClick(CottonCandyMakeButton clicked)
    {
        if (!_cottonCandyBlock.CanSelectColorShape) return;

        foreach (var button in _colorButtons)
        {
            button.SetSelected(button == clicked);
        }
        _selectedColor = (CottonCandyColor)clicked.Value;
        LogManager.Log($"[CottonCandyMinigame] 색 선택: {_selectedColor}");
        TryStartMaking();
    }

    private void OnShapeButtonClick(CottonCandyMakeButton clicked)
    {
        if (!_cottonCandyBlock.CanSelectColorShape) return;

        foreach (var button in _shapeButtons)
        {
            button.SetSelected(button == clicked);
        }
        _selectedShape = (CottonCandyShape)clicked.Value;
        LogManager.Log($"[CottonCandyMinigame] 모양 선택: {_selectedShape}");
        TryStartMaking();
    }
}
