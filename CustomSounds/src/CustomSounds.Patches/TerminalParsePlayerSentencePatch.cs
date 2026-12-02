using HarmonyLib;
using UnityEngine;

namespace CustomSounds.Patches;

/// <summary>The terminal commands: CUSTOMSOUNDS (or CS) LIST / RELOAD / REVERT / HELP.</summary>
[HarmonyPatch(typeof(Terminal), "ParsePlayerSentence")]
public static class TerminalParsePlayerSentencePatch
{
    private const string Help =
        "CustomSounds commands \n(Can also be used with 'CS' as an alias).\n\n" +
        ">CUSTOMSOUNDS LIST/L\nTo display all currently loaded sounds\n\n" +
        ">CUSTOMSOUNDS RELOAD/RL\nTo reload and apply sounds from the 'CustomSounds' folder and its subfolders.\n\n" +
        ">CUSTOMSOUNDS REVERT/RV\nTo unload all custom sounds and restore original game sounds\n\n";

    private const string NotSupported = "/!\\ ERROR /!\\ \nThis command is not supported in this version of CustomSounds\n\n";

    public static bool Prefix(Terminal __instance, ref TerminalNode __result)
    {
        string text = __instance.screenText != null ? __instance.screenText.text : null;
        if (string.IsNullOrEmpty(text))
            return true;

        int lastBreak = text.LastIndexOf('\n');
        string[] words = text.Substring(lastBreak + 1).Trim().ToLowerInvariant().Split(' ');
        if (words.Length < 2 || (words[0] != "customsounds" && words[0] != "cs"))
            return true;   // not ours (or the bare command): let the game handle it, as before

        Plugin.Instance.logger.LogInfo("Received terminal command: " + string.Join(" ", words));
        switch (words[1])
        {
            case "reload":
            case "rl":
                Plugin.Instance.RevertSounds();
                Plugin.Instance.ReloadSounds();
                __result = CreateTerminalNode(Plugin.SoundDataProcessor.DisplayTree(isListing: false, Plugin.SoundDataProcessor.BuildFolderTree(Plugin.soundDataList)));
                return false;
            case "revert":
            case "rv":
                Plugin.Instance.RevertSounds();
                __result = CreateTerminalNode("Game sounds reverted to original.\n\n");
                return false;
            case "list":
            case "l":
                __result = CreateTerminalNode(Plugin.SoundDataProcessor.DisplayTree(isListing: true, Plugin.SoundDataProcessor.BuildFolderTree(Plugin.soundDataList)));
                return false;
            case "help":
            case "h":
                __result = CreateTerminalNode(Help);
                return false;
            case "sync":
            case "s":
            case "unsync":
            case "u":
            case "fu":
            case "force-unsync":
                __result = CreateTerminalNode(NotSupported);
                return false;
            default:
                __result = CreateTerminalNode("Unknown customsounds command.\n\n");
                return false;
        }
    }

    private static TerminalNode CreateTerminalNode(string message)
    {
        TerminalNode node = ScriptableObject.CreateInstance<TerminalNode>();
        node.displayText = message;
        node.clearPreviousText = true;
        return node;
    }
}
