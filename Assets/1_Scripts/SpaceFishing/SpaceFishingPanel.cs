using Lunaria;
using UnityEngine;

public class SpaceFishingPanel : Panel<SpaceFishingPanel>
{
    private enum State
    {
        Idle,
        Fishing,
    }

    [SerializeField] private GameObject _infoObject;
    [SerializeField] private ItemThumbnail[] _rewardThumbnails;
    [SerializeField] private GameObject _moreRewardButton;
    [SerializeField] private Text _moreRewardCount;

    private State _state = State.Idle;

    protected void Update()
    {
        if (PopupManager.Instance.IsShownAnyPopup) return;
        if (InputManager.Instance.IsBlocked) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (_state is State.Fishing) return;
            HidePanel();
        }
        else if (Input.GetKeyDown(KeyCode.Space))
        {
            StartFishing();
        }
        else if (Input.GetKeyDown(KeyCode.F))
        {
            CancelFishing();
        }
    }

    protected override void OnShow(params object[] args)
    {
        GlobalManager.Instance.IsMinigamePlaying = true;
        _state = State.Idle;
        _infoObject.SetActive(true);
        _moreRewardButton.SetActive(false);
    }

    protected override void OnHide()
    {
        GlobalManager.Instance.IsMinigamePlaying = false;
        _state = State.Idle;
    }

    private void StartFishing()
    {
        if (_state is not State.Idle) return;
        _state = State.Fishing;
    }

    private void CancelFishing()
    {
        if (_state is not State.Fishing) return;
        _state = State.Idle;
    }

    public void OnInfoButtonClick()
    {
        _infoObject.SetActive(!_infoObject.activeSelf);
    }
}
