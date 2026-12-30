using System;

public class GameSetting : Singleton<GameSetting>
{
    public int RealMinutesPerGameDay { get; private set; }
    public int StartUserHp { get; private set; }
    public int MaximumUserHp { get; private set; }
    public int LunitesPerSolari { get; private set; }
    public int GrainsPerLunite { get; private set; }
    public int StartUserLunite { get; private set; }
    public int MaximumSolariCount { get; private set; }
    public int StartGameTimeSeconds { get; private set; }
    public int EndGameTimeSeconds { get; private set; }
    public float SpeedUpRate { get; private set; }
    public float MinSlimeGaugePer10Minutes { get; private set; }
    public float MaxSlimeGaugePer10Minutes { get; private set; }
    public int SlimeMinigameArtifactCutsceneId { get; private set; }
    public int PowderMinigameArtifactCutsceneId { get; private set; }
    public int CottonCandyMinigameArtifactCutsceneId { get; private set; }
    public int InitialInventoryUnlockedSlotCount { get; private set; }
    public int MaxInventorySlotCount { get; private set; }
    public int InitialQuickSlotCount { get; private set; }
    public int MaxQuickSlotCount { get; private set; }
    public int MaxFamiliarSlotCount { get; private set; }
    public int StartFamiliarSlotCount { get; private set; }
    public int FamiliarWorkingHours { get; private set; }
    public int FamiliarSummonedStartHp { get; private set; }
    public int FamiliarSummonedConsumingHpPerHour { get; private set; }
    public int FamiliarAutoRecoveryHpPerHour { get; private set; }
    public int FamiliarNoEnergyRecoveryHpHour { get; private set; }
    public int FamiliarWorkingConsumingHp { get; private set; }
    public int SpaceFishingCastHp { get; private set; }
    public int NextDayHpWithoutBed { get; private set; }

    public void InvokeLoadForSheet(SheetInfo sheetInfo)
    {
        foreach (var row in sheetInfo.Rows)
        {
            var name = (string)row[1];
            switch (name)
            {
                case "RealMinutesPerGameDay": RealMinutesPerGameDay = Convert.ToInt32(row[2]); break;
                case "StartUserHp": StartUserHp = Convert.ToInt32(row[2]); break;
                case "MaximumUserHp": MaximumUserHp = Convert.ToInt32(row[2]); break;
                case "LunitesPerSolari": LunitesPerSolari = Convert.ToInt32(row[2]); break;
                case "GrainsPerLunite": GrainsPerLunite = Convert.ToInt32(row[2]); break;
                case "StartUserLunite": StartUserLunite = Convert.ToInt32(row[2]); break;
                case "MaximumSolariCount": MaximumSolariCount = Convert.ToInt32(row[2]); break;
                case "StartGameTimeSeconds": StartGameTimeSeconds = Convert.ToInt32(row[2]); break;
                case "EndGameTimeSeconds": EndGameTimeSeconds = Convert.ToInt32(row[2]); break;
                case "SpeedUpRate": SpeedUpRate = Convert.ToSingle(row[2]); break;
                case "MinSlimeGaugePer10Minutes": MinSlimeGaugePer10Minutes = Convert.ToSingle(row[2]); break;
                case "MaxSlimeGaugePer10Minutes": MaxSlimeGaugePer10Minutes = Convert.ToSingle(row[2]); break;
                case "SlimeMinigameArtifactCutsceneId": SlimeMinigameArtifactCutsceneId = Convert.ToInt32(row[2]); break;
                case "PowderMinigameArtifactCutsceneId": PowderMinigameArtifactCutsceneId = Convert.ToInt32(row[2]); break;
                case "CottonCandyMinigameArtifactCutsceneId": CottonCandyMinigameArtifactCutsceneId = Convert.ToInt32(row[2]); break;
                case "InitialInventoryUnlockedSlotCount": InitialInventoryUnlockedSlotCount = Convert.ToInt32(row[2]); break;
                case "MaxInventorySlotCount": MaxInventorySlotCount = Convert.ToInt32(row[2]); break;
                case "InitialQuickSlotCount": InitialQuickSlotCount = Convert.ToInt32(row[2]); break;
                case "MaxQuickSlotCount": MaxQuickSlotCount = Convert.ToInt32(row[2]); break;
                case "MaxFamiliarSlotCount": MaxFamiliarSlotCount = Convert.ToInt32(row[2]); break;
                case "StartFamiliarSlotCount": StartFamiliarSlotCount = Convert.ToInt32(row[2]); break;
                case "FamiliarWorkingHours": FamiliarWorkingHours = Convert.ToInt32(row[2]); break;
                case "FamiliarSummonedStartHp": FamiliarSummonedStartHp = Convert.ToInt32(row[2]); break;
                case "FamiliarSummonedConsumingHpPerHour": FamiliarSummonedConsumingHpPerHour = Convert.ToInt32(row[2]); break;
                case "FamiliarAutoRecoveryHpPerHour": FamiliarAutoRecoveryHpPerHour = Convert.ToInt32(row[2]); break;
                case "FamiliarNoEnergyRecoveryHpHour": FamiliarNoEnergyRecoveryHpHour = Convert.ToInt32(row[2]); break;
                case "FamiliarWorkingConsumingHp": FamiliarWorkingConsumingHp = Convert.ToInt32(row[2]); break;
                case "SpaceFishingCastHp": SpaceFishingCastHp = Convert.ToInt32(row[2]); break;
                case "NextDayHpWithoutBed": NextDayHpWithoutBed = Convert.ToInt32(row[2]); break;
            }
        }
    }
}
