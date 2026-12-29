using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public partial class GameData
{
    private class LocalStringJson
    {
        public List<LocalString> list = new();
    }

    public class LocalString
    {
        public string ko;
        public string en;
        public string ja;
    }

    private Dictionary<string, LocalString> _localStringDictionaryCache = new();

    private void LoadLocalString(Dictionary<string, string> jsonTexts)
    {
        const string LocalDataPath = "LocalData/LocalData.json";
        const string LocalizationPath = "GameData/Localization.json";

        _localStringDictionaryCache.Clear();
        MergeLocalDataDictionary(jsonTexts, LocalDataPath);
        MergeLocalizationRows(jsonTexts, LocalizationPath);
    }

    private void MergeLocalDataDictionary(Dictionary<string, string> jsonTexts, string path)
    {
        if (!jsonTexts.TryGetValue(path, out var jsonText))
        {
            LogManager.LogError($"[GameData] LoadLocalString: JSON not found (path={path})");
            return;
        }

        var dictionary = JsonConvert.DeserializeObject<Dictionary<string, LocalString>>(jsonText);
        if (dictionary == null) return;
        foreach (var pair in dictionary)
        {
            _localStringDictionaryCache[pair.Key] = pair.Value;
        }
    }

    private void MergeLocalizationRows(Dictionary<string, string> jsonTexts, string path)
    {
        if (!jsonTexts.TryGetValue(path, out var jsonText))
        {
            LogManager.LogError($"[GameData] LoadLocalString: JSON not found (path={path})");
            return;
        }

        var root = JObject.Parse(jsonText);
        var rows = (JArray)root["rows"];
        if (rows == null) return;
        foreach (var rowToken in rows)
        {
            var row = (JArray)rowToken;
            var key = (string)row[0];
            if (string.IsNullOrEmpty(key)) continue;
            _localStringDictionaryCache[key] = new LocalString
            {
                ko = (string)row[1],
                en = (string)row[2],
                ja = (string)row[3],
            };
        }
    }

    public string GetLocalString(string key)
    {
        if (_localStringDictionaryCache.TryGetValue(key, out var value))
        {
            return CurrentLocalType switch
            {
                LocalType.Ko => value.ko,
                LocalType.En => value.en,
                LocalType.Ja => value.ja,
                _ => string.Empty,
            };
        }
        if (string.IsNullOrEmpty(key)) return string.Empty;
        return string.Empty;
    }
}