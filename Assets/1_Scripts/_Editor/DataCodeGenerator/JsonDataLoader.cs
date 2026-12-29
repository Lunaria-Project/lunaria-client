using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json.Linq;

public class SheetInfo
{
    public string FileName;
    public string SheetName;
    public string[] ColumnNames;
    public string[] ColumnTypes;
    public List<object[]> Rows;
}

public static class JsonDataLoader
{
    private const char PathSeparator = '/';

    /// <summary>
    /// data 폴더 기준 상대 경로(예: "GameData/Localization.json")를 키로 하는 JSON 텍스트를 불러온다.
    /// </summary>
    public static Dictionary<string, string> LoadJsonTexts()
    {
#if UNITY_EDITOR
        const string EditorOnlyFolderPrefix = "_meta/";

        var jsonTexts = new Dictionary<string, string>();
        var repoPath = Path.Combine(JsonDataRepositorySetting.GetRepoPath(), "data");
        if (!Directory.Exists(repoPath))
        {
            LogManager.LogError($"[JsonDataLoader] LoadJsonTexts: JSON repo not found (path={repoPath})");
            return jsonTexts;
        }

        foreach (var file in Directory.GetFiles(repoPath, "*.json", SearchOption.AllDirectories))
        {
            var relPath = Path.GetRelativePath(repoPath, file).Replace(Path.DirectorySeparatorChar, PathSeparator);
            if (relPath.StartsWith(EditorOnlyFolderPrefix)) continue;
            jsonTexts[relPath] = File.ReadAllText(file);
        }

        return jsonTexts;
#else
        var archivePath = GameDataArchive.FilePath;
        if (!File.Exists(archivePath))
        {
            LogManager.LogError($"[JsonDataLoader] LoadJsonTexts: Archive not found (path={archivePath})");
            return new Dictionary<string, string>();
        }

        return GameDataArchive.Read(archivePath);
#endif
    }

    public static List<SheetInfo> LoadAllSheets()
    {
        return LoadAllSheets(LoadJsonTexts());
    }

    public static List<SheetInfo> LoadAllSheets(Dictionary<string, string> jsonTexts)
    {
        var list = new List<SheetInfo>();

        foreach (var (relPath, text) in jsonTexts)
        {
            var root = JObject.Parse(text);

            var typesObj = (JObject)root["types"];
            var rowsArr = (JArray)root["rows"];

            if (typesObj == null || rowsArr == null) continue;

            var colNames = new List<string>();
            var colTypes = new List<string>();
            foreach (var prop in typesObj.Properties())
            {
                colNames.Add(prop.Name);
                colTypes.Add(prop.Value.ToString());
            }

            var rows = new List<object[]>();
            foreach (var rowToken in rowsArr)
            {
                var arr = ((JArray)rowToken).ToObject<object[]>();
                rows.Add(arr);
            }

            var firstSep = relPath.IndexOf(PathSeparator);
            var parentName = relPath.Substring(0, firstSep);
            var sheetName = Path.GetFileNameWithoutExtension(relPath);
            list.Add(new SheetInfo
            {
                FileName = parentName,
                SheetName = sheetName,
                ColumnNames = colNames.ToArray(),
                ColumnTypes = colTypes.ToArray(),
                Rows = rows
            });
        }

        return list;
    }
}
