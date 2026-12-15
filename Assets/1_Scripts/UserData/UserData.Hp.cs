using System;
using UnityEngine;

public partial class UserData // Hp
{
    public event Action OnUserHpChanged;

    public int UserHp => _userDataInfo.UserHp;
    public int MaxUserHp => _userDataInfo.MaxUserHp;

    private void InitUserHp(bool isNewUser)
    {
        // 기존 세이브에는 HP 필드가 없어 0으로 로드되므로 시작 HP로 보정한다.
        if (!isNewUser && _userDataInfo.MaxUserHp > 0) return;

        _userDataInfo.MaxUserHp = GameSetting.Instance.StartUserHp;
        _userDataInfo.UserHp = _userDataInfo.MaxUserHp;
    }

    public bool HasEnoughUserHp(int amount, bool showToastMessage = true)
    {
        if (amount <= UserHp) return true;

        LogManager.Log($"[UserHp] HasEnoughUserHp: HP 부족 (required={amount}, current={UserHp})");
        if (showToastMessage)
        {
            GlobalManager.Instance.ShowToastMessage(LocalizationKey.MinigameNotEnoughHpWarning.Text());
        }
        return false;
    }

    public bool TryUseUserHp(int amount, bool showToastMessage = true)
    {
        if (!HasEnoughUserHp(amount, showToastMessage)) return false;

        SetUserHp(UserHp - amount);
        return true;
    }

    public void RecoverUserHpFull()
    {
        SetUserHp(MaxUserHp);
    }

    private void SetUserHp(int hp)
    {
        _userDataInfo.UserHp = Mathf.Clamp(hp, 0, MaxUserHp);
        OnUserHpChanged?.Invoke();
    }
}
