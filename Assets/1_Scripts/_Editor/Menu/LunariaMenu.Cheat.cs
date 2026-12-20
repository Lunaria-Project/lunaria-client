#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.Build;

public static partial class LunariaMenu
{
    private const string ToggleCheatBuildMenuName = "Lunaria/Cheat/Cheat Build";
    private const string CheatDefineSymbol = "LUNARIA_CHEAT";

    private static NamedBuildTarget CurrentNamedBuildTarget =>
        NamedBuildTarget.FromBuildTargetGroup(EditorUserBuildSettings.selectedBuildTargetGroup);

    [MenuItem(ToggleCheatBuildMenuName)]
    private static void ToggleCheatBuild()
    {
        var namedBuildTarget = CurrentNamedBuildTarget;
        PlayerSettings.GetScriptingDefineSymbols(namedBuildTarget, out var defines);

        var isEnabled = defines.Contains(CheatDefineSymbol);
        var newDefines = isEnabled
            ? defines.Where(define => define != CheatDefineSymbol).ToArray()
            : defines.Append(CheatDefineSymbol).ToArray();
        PlayerSettings.SetScriptingDefineSymbols(namedBuildTarget, newDefines);

        LogManager.Log($"[Cheat] Menu: {CheatDefineSymbol} {(isEnabled ? "OFF" : "ON")} ({namedBuildTarget.TargetName})");
    }

    [MenuItem(ToggleCheatBuildMenuName, true)]
    private static bool ToggleCheatBuildValidate()
    {
        PlayerSettings.GetScriptingDefineSymbols(CurrentNamedBuildTarget, out var defines);
        Menu.SetChecked(ToggleCheatBuildMenuName, defines.Contains(CheatDefineSymbol));
        return true;
    }
}
#endif
