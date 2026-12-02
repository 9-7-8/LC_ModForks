using System.Linq;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;

namespace CustomSounds.Patches;

[HarmonyPatch(typeof(Terminal), "ParsePlayerSentence")]
public static class TerminalParsePlayerSentencePatch
{
	public static bool Prefix(Terminal __instance, ref TerminalNode __result)
	{
		string[] array = __instance.screenText.text.Split('\n');
		if (array.Length == 0)
		{
			return true;
		}
		string[] array2 = array.Last().Trim().ToLower()
			.Split(' ');
		if (array2.Length == 0 || (array2[0] != "customsounds" && array2[0] != "cs"))
		{
			return true;
		}
		Plugin.Instance.logger.LogInfo((object)("Received terminal command: " + string.Join(" ", array2)));
		if (array2.Length > 1 && (array2[0] == "customsounds" || array2[0] == "cs"))
		{
			switch (array2[1])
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
				if (NetworkManager.Singleton.IsHost)
				{
					__result = CreateTerminalNode("CustomSounds commands \n(Can also be used with 'CS' as an alias).\n\n>CUSTOMSOUNDS LIST/L\nTo display all currently loaded sounds\n\n>CUSTOMSOUNDS RELOAD/RL\nTo reload and apply sounds from the 'CustomSounds' folder and its subfolders.\n\n>CUSTOMSOUNDS REVERT/RV\nTo unload all custom sounds and restore original game sounds\n\n");
				}
				else
				{
					__result = CreateTerminalNode("CustomSounds commands \n(Can also be used with 'CS' as an alias).\n\n>CUSTOMSOUNDS LIST/L\nTo display all currently loaded sounds\n\n>CUSTOMSOUNDS RELOAD/RL\nTo reload and apply sounds from the 'CustomSounds' folder and its subfolders.\n\n>CUSTOMSOUNDS REVERT/RV\nTo unload all custom sounds and restore original game sounds\n\n");
				}
				return false;
			case "sync":
			case "s":
				__result = CreateTerminalNode("/!\\ ERROR /!\\ \nThis command is not supported in this version of CustomSounds\n\n");
				return false;
			case "unsync":
			case "u":
				__result = CreateTerminalNode("/!\\ ERROR /!\\ \nThis command is not supported in this version of CustomSounds\n\n");
				return false;
			case "fu":
			case "force-unsync":
				__result = CreateTerminalNode("/!\\ ERROR /!\\ \nThis command is not supported in this version of CustomSounds\n\n");
				return false;
			default:
				__result = CreateTerminalNode("Unknown customsounds command.\n\n");
				return false;
			}
		}
		return true;
	}

	private static TerminalNode CreateTerminalNode(string message)
	{
		TerminalNode val = ScriptableObject.CreateInstance<TerminalNode>();
		val.displayText = message;
		val.clearPreviousText = true;
		return val;
	}
}
