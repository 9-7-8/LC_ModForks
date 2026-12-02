using DiversityRemastered.Misc;
using DiversityRemastered.Player;
using GameNetcodeStuff;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Patches;

[HarmonyPatch(typeof(HUDManager))]
public class HUDPatch
{
	[HarmonyPatch(typeof(HUDManager), "Awake")]
	[HarmonyPostfix]
	private static void Awake(ref HUDManager __instance)
	{
		HUDManagerRevamp component = ((Component)__instance).gameObject.GetComponent<HUDManagerRevamp>();
		if (!((Object)(object)component))
		{
			((Component)__instance).gameObject.AddComponent<HUDManagerRevamp>();
			Diversity.mls.LogDebug((object)("Added HUDManagerRevamp to: " + ((Object)((Component)__instance).gameObject).name));
		}
	}

	[HarmonyPatch(typeof(HUDManager), "UnderwaterScreenFilters")]
	[HarmonyPostfix]
	private static void UnderwaterScreenFilters(HUDManager __instance)
	{
		PlayerControllerB localPlayerController = StartOfRound.Instance.localPlayerController;
		if (!((Object)(object)localPlayerController))
		{
			return;
		}
		PlayerRevamp component = ((Component)localPlayerController).gameObject.GetComponent<PlayerRevamp>();
		if (((Object)(object)component))
		{
			if (component.filter > 0f)
			{
				((Behaviour)__instance.audioListenerLowPass).enabled = true;
				__instance.audioListenerLowPass.cutoffFrequency = 20000f * (1f - component.filter);
			}
			else
			{
				((Behaviour)__instance.audioListenerLowPass).enabled = false;
				__instance.audioListenerLowPass.cutoffFrequency = 20000f * (1f - component.filter);
			}
		}
	}
}
