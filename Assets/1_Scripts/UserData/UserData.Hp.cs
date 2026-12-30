using System;
using UnityEngine;

public partial class UserData // Hp
{
    private const int MaxHpPercent = 100;

    public event Action OnUserHpChanged;

    public int UserHp => _userDataInfo.UserHp;
    public int MaxUserHp => Mathf.Min(_userDataInfo.MaxUserHp + _userDataInfo.TodayMaxUserHpBonus, GameSetting.Instance.MaximumUserHp);

    private void InitUserHp()
    {
        // 새 게임이나 HP 필드가 없는 기존 세이브는 0으로 들어오므로 시작 HP로 보정한다. (치트로 미리 넣은 값은 유지)
        if (_userDataInfo.MaxUserHp > 0) return;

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

    public bool TryRecoverUserHp(int amount, bool showToastMessage = true)
    {
        if (MaxUserHp <= UserHp)
        {
            LogManager.Log($"[UserHp] TryRecoverUserHp: HP가 이미 최대치 (current={UserHp}, max={MaxUserHp})");
            if (showToastMessage)
            {
                // TODO(지선): 로컬라이제이션 키 추가 후 교체
                GlobalManager.Instance.ShowToastMessage("@체력이 이미 가득 참");
            }
            return false;
        }

        SetUserHp(UserHp + amount);
        return true;
    }

    public bool CanAddNextDayMaxUserHpBonus(bool showToastMessage = true)
    {
        var nextDayMaxUserHp = _userDataInfo.MaxUserHp + GetNextDayMaxUserHpBonus();
        if (GameSetting.Instance.MaximumUserHp <= nextDayMaxUserHp)
        {
            LogManager.Log($"[UserHp] CanAddNextDayMaxUserHpBonus: 다음 날 최대 HP가 이미 상한 (nextDayMax={nextDayMaxUserHp}, maximum={GameSetting.Instance.MaximumUserHp})");
            if (showToastMessage)
            {
                // TODO(지선): 로컬라이제이션 키 추가 후 교체
                GlobalManager.Instance.ShowToastMessage("@더 이상 최대 체력을 늘릴 수 없음");
            }
            return false;
        }

        return true;
    }

    // 다음 날 보너스는 오늘 사용한 PlayerHpRecoveryNextDay 아이템 기록에서 계산한다.
    private int GetNextDayMaxUserHpBonus()
    {
        var bonus = 0;
        foreach (var (itemId, useCount) in _userDataInfo.DailyItemUseCounts)
        {
            var itemData = GameData.Instance.GetItemData(itemId);
            if (itemData.ItemType is not ItemType.PlayerHpRecoveryNextDay) continue;
            bonus += itemData.ItemValue * useCount;
        }
        return bonus;
    }

    public void RecoverUserHpFull()
    {
        SetUserHp(MaxUserHp);
    }

    private void RefreshUserHpOnNewDay(bool isFinishedByBed)
    {
        _userDataInfo.TodayMaxUserHpBonus = GetNextDayMaxUserHpBonus();
        if (isFinishedByBed)
        {
            RecoverUserHpFull();
        }
        else
        {
            SetUserHp(MaxUserHp * GameSetting.Instance.NextDayHpWithoutBed / MaxHpPercent);
        }
    }

    private void SetUserHp(int hp)
    {
        _userDataInfo.UserHp = Mathf.Clamp(hp, 0, MaxUserHp);
        OnUserHpChanged?.Invoke();
    }
}
