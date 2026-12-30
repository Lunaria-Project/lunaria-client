using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using UnityEngine;
using CompressionLevel = System.IO.Compression.CompressionLevel;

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
