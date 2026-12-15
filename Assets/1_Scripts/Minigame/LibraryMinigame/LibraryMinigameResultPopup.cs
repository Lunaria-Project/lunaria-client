using System;
using System.Collections.Generic;
using Generated;
using Lunaria;
using UnityEngine;

public struct LibraryMinigameResultPopupParameter : IPopupParameter
{
    public int ParchmentCount { get; init; }
    public Action RetryAction { get; init; }
    public Action HideAction { get; init; }
}

public class LibraryMinigameResultPopup : Popup<LibraryMinigameResultPopupParameter>
{
    [SerializeField] private LayoutSwitcher _layoutSwitcher;
    [SerializeField] private Text _titleText;
    [SerializeField] private Image _rewardImage;
    [SerializeField] private Text[] _scoreTexts;
    [SerializeField] private Text _resultText;
    [SerializeField] private Text _buttonText;
    [SerializeField] private GameObject _retryButton;

    private const string NormalLayoutKey = "Normal";
    private const string NoRewardLayoutKey = "NoReward";

    private Action _retryAction;
    private Action _hideAction;
    private readonly List<(int, long)> _rewards = new();

    protected override void OnShow(LibraryMinigameResultPopupParameter parameter)
    {
        _retryAction = parameter.RetryAction;
        _hideAction = parameter.HideAction;
        _rewards.Clear();

        var hasReward = parameter.ParchmentCount > 0;
        if (hasReward)
        {
            var minigameRewardData = GetMinigameRewardData();
            if (minigameRewardData == null)
            {
                hasReward = false;
            }
            else
            {
                var quantityPerShelf = minigameRewardData.RewardQuantities.GetAt(0);
                _rewards.Add((minigameRewardData.RewardIds.GetAt(0), quantityPerShelf * parameter.ParchmentCount));
            }
        }

        _layoutSwitcher.SetLayout(hasReward ? NormalLayoutKey : NoRewardLayoutKey);
        _titleText.SetText(hasReward ? LocalizationKey.LibraryMinigameResultPopup_Title : LocalizationKey.LibraryMinigameResultPopup_NoRewardTitle);
        _scoreTexts.SetTexts(LocalizationKey.LibraryMinigameResultPopup_Score.Format(parameter.ParchmentCount.ToPrice()));
        _buttonText.SetText(hasReward ? LocalizationKey.MinigameResultPopup_RewardButton : LocalizationKey.MinigameResultPopup_NoRewardButton);
        if (_retryButton != null) _retryButton.SetActive(true);

        if (hasReward)
        {
            var rewardData = GetParchmentRewardData();
            _rewardImage.SetSprite(ResourceManager.Instance.LoadSprite(rewardData.IconResourceKey));
            _resultText.SetText(LocalizationKey.LibraryMinigameResultPopup_Description.Format(rewardData.Name, _rewards[0].Item2));
        }
        else
        {
            _resultText.SetText(LocalizationKey.LibraryMinigameResultPopup_NoRewardDescription);
        }
        return;

        MinigameRewardData GetMinigameRewardData()
        {
            foreach (var data in GameData.Instance.DTMinigameRewardData)
            {
                if (data.MinigameType != MinigameType.Library) continue;
                return data;
            }
            return null;
        }

        ItemData GetParchmentRewardData()
        {
            foreach (var (id, _) in _rewards)
            {
                var itemData = GameData.Instance.GetItemData(id);
                if (itemData == null) continue;
                return itemData;
            }
            return null;
        }
    }

    protected override bool OnHideByEscapeKey()
    {
        OnCloseButtonClick();
        return false;
    }

    protected override void OnHide()
    {
        if (_rewards.Count > 0)
        {
            UserData.Instance.AddRewards(_rewards);
            UserData.Instance.RecordPlayerMinigameRewards(MinigameType.Library, _rewards);
        }

        var infoData = GameData.Instance.GetMinigameInfoData(MinigameType.Library);
        if (infoData != null) GameTimeManager.Instance.AddHours(infoData.DurationHours);
    }

    public void OnRetryButtonClick()
    {
        _retryAction?.Invoke();
        OnHideButtonClick();
    }

    public void OnCloseButtonClick()
    {
        _hideAction?.Invoke();
        OnHideButtonClick();
    }
}
