using System;
using System.Collections.Generic;
using Newtonsoft.Json;

public enum FamiliarState
{
    Idle,
    Summoned,
    Working,
    NoEnergy,
    WorkDone,
}

public class FamiliarInfo
{
    public int FamiliarId;
    public int CurrentHp;
    public FamiliarState State;
    public MinigameType WorkingMinigameType;
    public long WorkEndGameSeconds;
    public long LastHpUpdatedGameSeconds;
    public long NoEnergyElapsedSeconds;

    [JsonIgnore]
    public int WorkRemainMinutes
    {
        get
        {
            if (State is not FamiliarState.Working) return 0;
            var remainSeconds = WorkEndGameSeconds - GameTimeManager.Instance.CurrentGameTime.TotalSeconds;
            return remainSeconds <= 0 ? 0 : TimeUtil.SecondsToMinutes(remainSeconds);
        }
    }
}

public partial class UserData // Familiar
{
    public event Action OnFamiliarChanged;

    private const float NoEnergyReleaseHpRatio = 0.5f;

    public IReadOnlyList<FamiliarInfo> Familiars => _userDataInfo.Familiars;
    public int UnlockedFamiliarSlotCount => _userDataInfo.UnlockedFamiliarSlotCount;
    public bool HasSummonedFamiliar => _userDataInfo.Familiars.Exists(familiar => familiar.State is FamiliarState.Summoned);

    public bool TryAddFamiliar(int familiarCallItemId, bool showToastMessage = true)
    {
        if (!CanAddFamiliar(familiarCallItemId, showToastMessage)) return false;

        // 하나의 소환 아이템에 여러 패밀리어가 매칭될 수 있어, 아직 보유하지 않은 패밀리어 중 하나를 랜덤으로 뽑는다.
        var familiarIds = GetAddableFamiliarIds(familiarCallItemId);
        var familiarId = familiarIds[UnityEngine.Random.Range(0, familiarIds.Count)];
        _userDataInfo.AddFamiliar(familiarId);
        OnFamiliarChanged?.Invoke();
        return true;
    }

    public bool CanAddFamiliar(int familiarCallItemId, bool showToastMessage = true)
    {
        if (UnlockedFamiliarSlotCount <= _userDataInfo.Familiars.Count)
        {
            LogManager.Log($"[Familiar] CanAddFamiliar: 패밀리어 슬롯이 가득 참 (familiarCallItemId={familiarCallItemId})");
            if (showToastMessage)
            {
                GlobalManager.Instance.ShowToastMessage(LocalizationKey.Familiar_ExcessCountWarning.Text());
            }
            return false;
        }

        if (GetAddableFamiliarIds(familiarCallItemId).Count == 0)
        {
            LogManager.Log($"[Familiar] CanAddFamiliar: 소환 가능한 패밀리어를 모두 보유함 (familiarCallItemId={familiarCallItemId})");
            if (showToastMessage)
            {
                GlobalManager.Instance.ShowToastMessage(LocalizationKey.Familiar_DuplicationWarning.Text());
            }
            return false;
        }

        return true;
    }

    private List<int> GetAddableFamiliarIds(int familiarCallItemId)
    {
        var result = new List<int>();
        foreach (var familiarCallData in GameData.Instance.GetFamiliarCallDataListByItemId(familiarCallItemId))
        {
            if (HasFamiliar(familiarCallData.FamiliarId)) continue;
            result.Add(familiarCallData.FamiliarId);
        }
        return result;
    }

    private bool HasFamiliar(int familiarId)
    {
        foreach (var familiar in Familiars)
        {
            if (familiar.FamiliarId == familiarId) return true;
        }
        return false;
    }

    public void SummonFamiliar(FamiliarInfo familiar)
    {
        if (familiar.State is not FamiliarState.Idle) return;

        familiar.State = FamiliarState.Summoned;
        familiar.LastHpUpdatedGameSeconds = GameTimeManager.Instance.CurrentGameTime.TotalSeconds;
        ConsumeFamiliarHp(familiar, GameSetting.Instance.FamiliarSummonedStartHp);
        OnFamiliarChanged?.Invoke();
    }

    public void UnsummonFamiliar(FamiliarInfo familiar)
    {
        if (familiar.State is not FamiliarState.Summoned) return;

        familiar.State = FamiliarState.Idle;
        familiar.LastHpUpdatedGameSeconds = GameTimeManager.Instance.CurrentGameTime.TotalSeconds;
        OnFamiliarChanged?.Invoke();
    }

    public bool TryRecoverFamiliarHp(FamiliarInfo familiar, int amount, bool showToastMessage = true)
    {
        // TODO(지선): 패밀리어 선택 팝업 차원에서 막아야 함
        if (familiar.State is FamiliarState.Working or FamiliarState.WorkDone)
        {
            LogManager.Log($"[Familiar] TryRecoverFamiliarHp: 근무 중이거나 근무 완료 상태라 회복 불가 (familiarId={familiar.FamiliarId}, state={familiar.State})");
            if (showToastMessage)
            {
                // TODO(지선): 로컬라이제이션 키 추가 후 교체
                GlobalManager.Instance.ShowToastMessage("@근무 중인 패밀리어는 회복할 수 없음");
            }
            return false;
        }

        var maxHp = GameData.Instance.GetFamiliarCallData(familiar.FamiliarId).MaxHp;
        if (maxHp <= familiar.CurrentHp)
        {
            LogManager.Log($"[Familiar] TryRecoverFamiliarHp: 패밀리어 HP가 이미 최대치 (familiarId={familiar.FamiliarId}, hp={familiar.CurrentHp}, max={maxHp})");
            if (showToastMessage)
            {
                // TODO(지선): 로컬라이제이션 키 추가 후 교체
                GlobalManager.Instance.ShowToastMessage("@패밀리어 체력이 이미 가득 참");
            }
            return false;
        }

        RecoverFamiliarHp(familiar, amount);
        // 아이템으로 회복하면 탈진 상태에서 바로 풀려난다.
        if (familiar.State is FamiliarState.NoEnergy && familiar.CurrentHp > 0)
        {
            familiar.State = FamiliarState.Idle;
            familiar.NoEnergyElapsedSeconds = 0;
            familiar.LastHpUpdatedGameSeconds = GameTimeManager.Instance.CurrentGameTime.TotalSeconds;
        }
        OnFamiliarChanged?.Invoke();
        return true;
    }

    public bool TryRecoverFamiliarHpFull(FamiliarInfo familiar, bool showToastMessage = true)
    {
        var maxHp = GameData.Instance.GetFamiliarCallData(familiar.FamiliarId).MaxHp;
        return TryRecoverFamiliarHp(familiar, maxHp, showToastMessage);
    }

    public bool CanStartFamiliarWork(FamiliarInfo familiar)
    {
        if (familiar.State is not (FamiliarState.Idle or FamiliarState.Summoned)) return false;
        return familiar.CurrentHp >= GameSetting.Instance.FamiliarWorkingConsumingHp;
    }

    public void StartFamiliarWork(FamiliarInfo familiar, MinigameType minigameType)
    {
        if (!CanStartFamiliarWork(familiar))
        {
            LogManager.LogError($"[Familiar] StartFamiliarWork: 근무를 시작할 수 없는 패밀리어 (familiarId={familiar.FamiliarId}, state={familiar.State}, hp={familiar.CurrentHp})");
            return;
        }

        var durationHours = GameData.Instance.GetMinigameInfoData(minigameType).FamiliarDurationHours;
        familiar.CurrentHp -= GameSetting.Instance.FamiliarWorkingConsumingHp;
        familiar.State = FamiliarState.Working;
        familiar.WorkingMinigameType = minigameType;
        familiar.WorkEndGameSeconds = GameTimeManager.Instance.CurrentGameTime.TotalSeconds + durationHours * TimeUtil.SecondsPerHour;
        OnFamiliarChanged?.Invoke();
    }

    public long GetWorkRemainSeconds(FamiliarInfo familiar)
    {
        if (familiar.State is not FamiliarState.Working) return 0;
        return Math.Max(0, familiar.WorkEndGameSeconds - GameTimeManager.Instance.CurrentGameTime.TotalSeconds);
    }

    public long GetNoEnergyRemainSeconds(FamiliarInfo familiar)
    {
        if (familiar.State is not FamiliarState.NoEnergy) return 0;

        var elapsedSeconds = familiar.NoEnergyElapsedSeconds + GameTimeManager.Instance.CurrentGameTime.TotalSeconds - familiar.LastHpUpdatedGameSeconds;
        return Math.Max(0, GetNoEnergyRecoverySeconds() - elapsedSeconds);
    }

    private void UpdateFamiliarWork()
    {
        var isChanged = false;
        var currentSeconds = GameTimeManager.Instance.CurrentGameTime.TotalSeconds;
        foreach (var familiar in _userDataInfo.Familiars)
        {
            if (familiar.State is not FamiliarState.Working) continue;
            if (familiar.WorkEndGameSeconds > currentSeconds) continue;

            EndFamiliarWork(familiar, currentSeconds);
            isChanged = true;
        }

        if (isChanged)
        {
            OnFamiliarChanged?.Invoke();
        }
    }

    private void UpdateFamiliarHp()
    {
        var isChanged = false;
        var currentSeconds = GameTimeManager.Instance.CurrentGameTime.TotalSeconds;
        foreach (var familiar in _userDataInfo.Familiars)
        {
            if (familiar.State is FamiliarState.Working or FamiliarState.WorkDone) continue;

            if (familiar.State is FamiliarState.NoEnergy)
            {
                RecoverNoEnergyFamiliarHp(familiar, currentSeconds - familiar.LastHpUpdatedGameSeconds);
                familiar.LastHpUpdatedGameSeconds = currentSeconds;
                isChanged = true;
                continue;
            }

            var elapsedHours = TimeUtil.SecondsToHours(currentSeconds - familiar.LastHpUpdatedGameSeconds);
            if (elapsedHours <= 0) continue;

            familiar.LastHpUpdatedGameSeconds += elapsedHours * TimeUtil.SecondsPerHour;
            if (familiar.State is FamiliarState.Summoned)
            {
                ConsumeFamiliarHp(familiar, elapsedHours * GameSetting.Instance.FamiliarSummonedConsumingHpPerHour);
            }
            else
            {
                RecoverFamiliarHp(familiar, elapsedHours * GameSetting.Instance.FamiliarAutoRecoveryHpPerHour);
            }
            isChanged = true;
        }

        if (isChanged)
        {
            OnFamiliarChanged?.Invoke();
        }
    }

    private void RefreshFamiliarsOnNewDay()
    {
        // 일시적 패밀리어는 하루가 지나면 사라지고, 근무 중이던 패밀리어는 대기 상태로 돌아간다.
        _userDataInfo.Familiars.RemoveAll(familiar => GameData.Instance.GetFamiliarCallData(familiar.FamiliarId).IsTemporary);

        var startSeconds = GameSetting.Instance.StartGameTimeSeconds;
        var sleepSeconds = TimeUtil.SecondsPerDay - GameSetting.Instance.EndGameTimeSeconds + startSeconds;
        var sleepHours = TimeUtil.SecondsToHours(sleepSeconds);
        foreach (var familiar in _userDataInfo.Familiars)
        {
            if (familiar.State is FamiliarState.Working)
            {
                EndFamiliarWork(familiar, startSeconds);
            }

            if (familiar.State is FamiliarState.NoEnergy)
            {
                RecoverNoEnergyFamiliarHp(familiar, sleepSeconds);
            }
            else
            {
                RecoverFamiliarHp(familiar, sleepHours * GameSetting.Instance.FamiliarAutoRecoveryHpPerHour);
            }
            familiar.LastHpUpdatedGameSeconds = startSeconds;
        }
        OnFamiliarChanged?.Invoke();
    }

    private static void ConsumeFamiliarHp(FamiliarInfo familiar, int amount)
    {
        familiar.CurrentHp = Math.Max(0, familiar.CurrentHp - amount);
        if (familiar.CurrentHp > 0) return;

        familiar.State = FamiliarState.NoEnergy;
        familiar.NoEnergyElapsedSeconds = 0;
    }

    private static void RecoverFamiliarHp(FamiliarInfo familiar, int amount)
    {
        var maxHp = GameData.Instance.GetFamiliarCallData(familiar.FamiliarId).MaxHp;
        familiar.CurrentHp = Math.Min(maxHp, familiar.CurrentHp + amount);
    }

    private static void RecoverNoEnergyFamiliarHp(FamiliarInfo familiar, long elapsedSeconds)
    {
        var maxHp = GameData.Instance.GetFamiliarCallData(familiar.FamiliarId).MaxHp;
        var releaseHp = (int)Math.Ceiling(maxHp * NoEnergyReleaseHpRatio);
        var recoverySeconds = GetNoEnergyRecoverySeconds();

        familiar.NoEnergyElapsedSeconds += elapsedSeconds;
        if (familiar.NoEnergyElapsedSeconds >= recoverySeconds)
        {
            familiar.CurrentHp = releaseHp;
            familiar.NoEnergyElapsedSeconds = 0;
            familiar.State = FamiliarState.Idle;
            return;
        }

        familiar.CurrentHp = (int)(releaseHp * familiar.NoEnergyElapsedSeconds / recoverySeconds);
    }

    private static long GetNoEnergyRecoverySeconds()
    {
        return (long)GameSetting.Instance.FamiliarNoEnergyRecoveryHpHour * TimeUtil.SecondsPerHour;
    }

    private void EndFamiliarWork(FamiliarInfo familiar, long endGameSeconds)
    {
        familiar.State = FamiliarState.WorkDone;
        familiar.WorkEndGameSeconds = 0;
        familiar.LastHpUpdatedGameSeconds = endGameSeconds;
        // TODO(지선): 보상 버튼을 눌렀을 때 보상받게 작업 필요
        AddFamiliarWorkRewards(familiar);
    }

    private void AddFamiliarWorkRewards(FamiliarInfo familiar)
    {
        var minigameType = familiar.WorkingMinigameType;
        var infoData = GameData.Instance.GetMinigameInfoData(minigameType);
        var rewardCount = Math.Min(infoData.FamiliarRewardIds.Count, infoData.FamiliarRewardQuantities.Count);
        if (infoData.FamiliarRewardIds.Count != infoData.FamiliarRewardQuantities.Count)
        {
            LogManager.LogError("[Familiar] AddFamiliarWorkRewards: 패밀리어 보상 아이템과 수량의 개수가 일치하지 않습니다.");
        }
        
        for (var i = 0; i < rewardCount; i++)
        {
            var itemId = infoData.FamiliarRewardIds[i];
            var quantity = infoData.FamiliarRewardQuantities[i];
            if (quantity <= 0) continue;

            AddReward(itemId, quantity);
            RecordFamiliarMinigameReward(minigameType, familiar.FamiliarId, itemId, quantity);
        }
    }
}