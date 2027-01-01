using System;

public partial class GameData : Singleton<GameData>
{
    public enum LocalType
    {
        Ko, En, Ja,
    }
    
    public event Action OnLocalTypeChanged;

    public LocalType CurrentLocalType { get; private set; } = LocalType.Ko;

    public void SetLocalType(LocalType localType)
    {
        if (CurrentLocalType == localType) return;

        PlayerPrefsManager.SetEnum(PrefKey.LocalType, localType);
        // 이름, 대사 등은 로드 시점의 언어로 만들어지므로 데이터를 다시 로드한다
        LoadGameData();
        OnLocalTypeChanged?.Invoke();
    }

    public void LoadGameData()
    {
        CurrentLocalType = PlayerPrefsManager.GetEnum<LocalType>(PrefKey.LocalType);

        var jsonTexts = JsonDataLoader.LoadJsonTexts();
        var sheets = JsonDataLoader.LoadAllSheets(jsonTexts);
        if (sheets.IsNullOrEmpty())
        {
            LogManager.LogWarning("[GameDataRuntimeLoader] No sheets found.");
            return;
        }

        LoadLocalString(jsonTexts);
        
        const string EnumDataFileName = "Enum";
        const string GameSettingDataFileName = "GameSetting";
        const string LocalizationDataFileName = "Localization";

        foreach (var sheetInfo in sheets)
        {
            var isEnumData = string.Equals(sheetInfo.SheetName, EnumDataFileName, StringComparison.OrdinalIgnoreCase);
            if (isEnumData) continue;
            var isGameSettingData = string.Equals(sheetInfo.SheetName, GameSettingDataFileName, StringComparison.OrdinalIgnoreCase);
            if (isGameSettingData)
            {
                GameSetting.Instance.InvokeLoadForSheet(sheetInfo);
                continue;
            }
            var isLocalizationData = string.Equals(sheetInfo.SheetName, LocalizationDataFileName, StringComparison.OrdinalIgnoreCase);
            if (isLocalizationData)
            {
                LoadLocalization(sheetInfo);
                continue;
            }
            InvokeLoadForSheet(sheetInfo.SheetName, sheetInfo.Rows);
        }
    }
}