using DiversityRemastered.Player;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Patches;

[HarmonyPatch(typeof(SoundManager))]
internal class SoundManagerPatch
{
	[HarmonyPatch(typeof(SoundManager), "SetPlayerVoiceFilters")]
	[HarmonyPostfix]
	private static void SetPlayerVoiceFilters(SoundManager __instance)
	{
		for (int i = 0; i < StartOfRound.Instance.allPlayerScripts.Length; i++)
		{
			if (!StartOfRound.Instance.allPlayerScripts[i].isPlayerDead && (Object)(object)StartOfRound.Instance.allPlayerScripts[i] != (Object)(object)StartOfRound.Instance.localPlayerController)
			{
				PlayerRevamp component = ((Component)StartOfRound.Instance.localPlayerController).gameObject.GetComponent<PlayerRevamp>();
				if (!((Object)(object)component))
				{
					break;
				}
				if (DiversityManager.playersHidden && !StartOfRound.Instance.localPlayerController.isPlayerDead)
				{
					__instance.diageticMixer.SetFloat($"PlayerVolume{i}", -80f);
				}
			}
		}
	}

	[HarmonyPatch(typeof(SoundManager), "PlayAmbientSound")]
	[HarmonyPrefix]
	private static bool PlayAmbientSound(SoundManager __instance)
	{
		PlayerRevamp component = ((Component)StartOfRound.Instance.localPlayerController).gameObject.GetComponent<PlayerRevamp>();
		if (((Object)(object)component) && (component.inStairs || component.inMaze))
		{
			return false;
		}
		return true;
	}
}
