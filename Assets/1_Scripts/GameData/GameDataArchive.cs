using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using UnityEngine;
using CompressionLevel = System.IO.Compression.CompressionLevel;

/// <summary>
/// 데이터 JSON들을 압축된 바이너리 파일 하나로 묶고 푼다. (빌드 전용, 에디터에서는 JSON을 직접 읽는다)
/// </summary>
public static class GameDataArchive
{
    public static string DirectoryPath => Path.Combine(Application.streamingAssetsPath, "data");
    public static string FilePath => Path.Combine(DirectoryPath, "lunaria.bytes");

    public static void Write(string filePath, Dictionary<string, string> jsonTexts)
    {
        using var fileStream = File.Create(filePath);
        using var gzipStream = new GZipStream(fileStream, CompressionLevel.Optimal);
        using var writer = new BinaryWriter(gzipStream);

        writer.Write(jsonTexts.Count);
        foreach (var (path, jsonText) in jsonTexts)
        {
            writer.Write(path);
            writer.Write(jsonText);
        }
    }

    public static Dictionary<string, string> Read(string filePath)
    {
        using var fileStream = File.OpenRead(filePath);
        using var gzipStream = new GZipStream(fileStream, CompressionMode.Decompress);
        using var reader = new BinaryReader(gzipStream);

        var count = reader.ReadInt32();
        var jsonTexts = new Dictionary<string, string>(count);
        for (var i = 0; i < count; i++)
        {
            var path = reader.ReadString();
            jsonTexts[path] = reader.ReadString();
        }

        return jsonTexts;
    }
}
