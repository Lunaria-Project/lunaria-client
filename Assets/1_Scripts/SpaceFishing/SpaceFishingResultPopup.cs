using System.Collections.Generic;
using Lunaria;
using UnityEngine;

public struct SpaceFishingResultPopupParameter : IPopupParameter
{
    public List<(int Id, long Quantity)> Rewards { get; init; }
}

public class SpaceFishingResultPopup : Popup<SpaceFishingResultPopupParameter>
{
    [SerializeField] private ItemThumbnail[] _rewardThumbnails;
    [SerializeField] private GameObject _emptyObject;
    [SerializeField] private float _keyInputDelay = 1f;

    private float _keyInputEnableTime;

    protected override void OnShow(SpaceFishingResultPopupParameter parameter)
    {
        // 줄감기 연타 중에 하루가 끝나면 누르던 스페이스바로 팝업이 바로 닫힌다
        _keyInputEnableTime = Time.unscaledTime + _keyInputDelay;

        var rewards = parameter.Rewards;
        LogManager.Assert(rewards.Count <= _rewardThumbnails.Length, $"[SpaceFishingResultPopup] OnShow: Reward count({rewards.Count}) must be <= thumbnail count({_rewardThumbnails.Length})");

        _emptyObject.SetActive(rewards.Count == 0);
        for (var i = 0; i < _rewardThumbnails.Length; i++)
        {
            var thumbnail = _rewardThumbnails.GetAt(i);
            var hasReward = i < rewards.Count;
            thumbnail.gameObject.SetActive(hasReward);
            if (!hasReward) continue;

            var (id, quantity) = rewards.GetAt(i);
            thumbnail.SetData(id, quantity);
        }
    }

    protected override void OnHide() { }

    protected override void OnKeyInput()
    {
        if (Time.unscaledTime < _keyInputEnableTime) return;
        if (Input.GetKeyDown(KeyCode.Space))
        {
            OnHideButtonClick();
        }
    }
}
