using System;
using System.Collections.Generic;
using Generated;
using Lunaria;
using UnityEngine;

public struct CottonCandyMinigameResultPopupParameter : IPopupParameter
{
    public int Score { get; init; }
    public Action RetryAction { get; init; }
    public Action HideAction { get; init; }
}

public class CottonCandyMinigameResultPopup : Popup<CottonCandyMinigameResultPopupParameter>
{
    [SerializeField] private LayoutSwitcher _layoutSwitcher;
    [SerializeField] private Text _titleText;
    [SerializeField] private Text _descriptionText;
    [SerializeField] private Text _buttonText;
    [SerializeField] private Image _rewardImage;
    [SerializeField] private Text _rewardQuantityText;
    [SerializeField] private GameObject _retryButton; //TODO(지선)

    private const string NormalLayoutKey = "Normal";
    private const string NoRewardLayoutKey = "NoReward";

    private Action _retryAction;
    private Action _hideAction;
    private readonly List<(int Id, long Quantity)> _rewards = new();

    protected override void OnShow(CottonCandyMinigameResultPopupParameter parameter)
    {
        _retryAction = parameter.RetryAction;
        _hideAction = parameter.HideAction;

        var hasReward = GameData.Instance.TryGetMinigameRewards(MinigameType.CottonCandy, parameter.Score, _rewards);
        _layoutSwitcher.SetLayout(hasReward ? NormalLayoutKey : NoRewardLayoutKey);

        _titleText.SetText(hasReward ? LocalizationKey.MinigameResultPopup_Title.Text() : LocalizationKey.MinigameResultPopup_NoRewardTitle.Text());
        _descriptionText.SetText(hasReward ? LocalizationKey.CottonCandyMinigameResultPopup_Description.Text() : LocalizationKey.CottonCandyMinigameResultPopup_NoRewardDescription.Text());
        _buttonText.SetText(hasReward ? LocalizationKey.MinigameResultPopup_RewardButton.Text() : LocalizationKey.MinigameResultPopup_NoRewardButton.Text());

        if (!hasReward) return;

        var reward = _rewards.GetAt(0);
        var itemData = GameData.Instance.GetItemData(reward.Id);
        _rewardImage.SetSprite(ResourceManager.Instance.LoadSprite(itemData.IconResourceKey));
        _rewardQuantityText.SetText(LocalizationKey.ItemCount1.Format(reward.Quantity));
    }

    protected override void OnHide()
    {
        UserData.Instance.AddRewards(_rewards);
        UserData.Instance.RecordPlayerMinigameRewards(MinigameType.CottonCandy, _rewards);

        var infoData = GameData.Instance.GetMinigameInfoData(MinigameType.CottonCandy);
        GameTimeManager.Instance.AddHours(infoData.DurationHours);
    }

    protected override bool OnHideByEscapeKey()
    {
        OnCloseButtonClick();
        return false;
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
