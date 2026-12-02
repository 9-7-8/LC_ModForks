using DiversityRemastered.Player;
using GameNetcodeStuff;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Patches;

[HarmonyPatch(typeof(PlayerControllerB))]
public class PlayerControllerBPatch
{
	public static Transform InteractorSource;

	public static PlayerControllerB player;

	[HarmonyPatch(typeof(PlayerControllerB), "Awake")]
	[HarmonyPrefix]
	public static void Awake(PlayerControllerB __instance)
	{
		PlayerRevamp component = ((Component)__instance).gameObject.GetComponent<PlayerRevamp>();
		if (!((Object)(object)component))
		{
			((Component)__instance).gameObject.AddComponent<PlayerRevamp>();
			Diversity.mls.LogInfo((object)("Added PlayerRevamp to: " + ((Object)((Component)__instance).gameObject).name));
		}
	}

	[HarmonyPatch(typeof(PlayerControllerB), "CheckConditionsForSinkingInQuicksand")]
	[HarmonyPrefix]
	private static bool CheckConditionsForSinkingInQuicksand(PlayerControllerB __instance, ref bool __result)
	{
		PlayerRevamp component = ((Component)__instance).gameObject.GetComponent<PlayerRevamp>();
		if (component.sinkingFromWalker)
		{
			__result = true;
			return false;
		}
		return true;
	}

	[HarmonyPostfix]
	[HarmonyPatch(typeof(PlayerControllerB), "LateUpdate")]
	private static void LateUpdate(PlayerControllerB __instance)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		PlayerRevamp component = ((Component)__instance).gameObject.GetComponent<PlayerRevamp>();
		if (((Object)(object)component) && ((Component)__instance).gameObject.transform.position.y > -350f && !__instance.isPlayerDead)
		{
			component.kidnapped = false;
		}
	}

	[HarmonyPatch(typeof(PlayerControllerB), "KillPlayerClientRpc")]
	[HarmonyPostfix]
	private static void KillPlayerClientRpc(PlayerControllerB __instance)
	{
		PlayerRevamp component = ((Component)__instance).gameObject.GetComponent<PlayerRevamp>();
		if (((Object)(object)component))
		{
			component.OnDeath();
		}
	}
}
