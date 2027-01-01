using System.Collections.Generic;
using UnityEngine;

public static class ScreenUtil
{
    private static readonly Vector2Int[] WindowSizeCandidates =
    {
        new(1280, 720),
        new(1600, 900),
        new(1920, 1080),
        new(2560, 1440),
    };

    public static bool IsWindowed => Screen.fullScreenMode is FullScreenMode.Windowed;

    public static List<Vector2Int> GetAvailableWindowSizes()
    {
        var displayInfo = Screen.mainWindowDisplayInfo;
        var result = new List<Vector2Int>();
        foreach (var size in WindowSizeCandidates)
        {
            if (size.x >= displayInfo.width || size.y >= displayInfo.height) continue;
            result.Add(size);
        }

        if (result.Count <= 0)
        {
            result.Add(WindowSizeCandidates.GetAt(0));
        }
        return result;
    }

    public static int GetSavedWindowSizeIndex(List<Vector2Int> windowSizes)
    {
        var savedWidth = PlayerPrefsManager.GetInt(PrefKey.WindowWidth);
        var index = windowSizes.FindIndex(size => size.x == savedWidth);
        return index >= 0 ? index : windowSizes.Count - 1;
    }

    public static void SetWindowed(Vector2Int size)
    {
        PlayerPrefsManager.SetInt(PrefKey.WindowWidth, size.x);
        Screen.SetResolution(size.x, size.y, FullScreenMode.Windowed);
    }

    public static void SetFullScreen()
    {
        var displayInfo = Screen.mainWindowDisplayInfo;
        Screen.SetResolution(displayInfo.width, displayInfo.height, FullScreenMode.FullScreenWindow);
    }
}
