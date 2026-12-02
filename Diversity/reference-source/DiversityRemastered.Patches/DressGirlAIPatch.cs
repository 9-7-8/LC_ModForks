using System.Linq;
using DiversityRemastered.Monsters;
using DiversityRemastered.Player;
using GameNetcodeStuff;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Patches;

[HarmonyPatch(typeof(DressGirlAI))]
internal class DressGirlAIPatch
{
	[HarmonyPatch(typeof(DressGirlAI), "BeginChasing")]
	[HarmonyPostfix]
	private static void BeginChasing(DressGirlAI __instance)
	{
		if (Configuration.dressGirlRevamp.Value && Configuration.dressGirlIsolation.Value && !((Object)(object)__instance.hauntingPlayer == (Object)null))
		{
			PlayerRevamp component = ((Component)__instance.hauntingPlayer).GetComponent<PlayerRevamp>();
			if (((Object)(object)component))
			{
				component.dressGirlHaunt = true;
			}
		}
	}

	[HarmonyPatch(typeof(DressGirlAI), "StopChasing")]
	[HarmonyPostfix]
	private static void StopChasing(DressGirlAI __instance)
	{
		if (!Configuration.dressGirlRevamp.Value || !Configuration.dressGirlIsolation.Value || (Object)(object)__instance.hauntingPlayer == (Object)null)
		{
			return;
		}
		PlayerRevamp component = ((Component)__instance.hauntingPlayer).GetComponent<PlayerRevamp>();
		if (!((Object)(object)component))
		{
			return;
		}
		component.dressGirlHaunt = false;
		DiversitySoundManager.StopSoundBypass();
		if (DiversitySoundManager.Instance.currentGirlAudios.Count <= 0)
		{
			return;
		}
		foreach (GameObject item in DiversitySoundManager.Instance.currentGirlAudios.ToList())
		{
			item.GetComponent<AudioSource>().Stop();
			DiversitySoundManager.DeleteAudio(item);
			DiversitySoundManager.Instance.currentGirlAudios.Remove(item);
		}
	}

	[HarmonyPatch(typeof(DressGirlAI), "OnCollideWithPlayer")]
	[HarmonyPrefix]
	private static void OnCollideWithPlayer(DressGirlAI __instance, Collider other)
	{
		PlayerControllerB val = ((EnemyAI)__instance).MeetsStandardPlayerCollisionConditions(other, false, true);
		if ((Object)(object)val != (Object)null && (Object)(object)val == (Object)(object)__instance.hauntingPlayer)
		{
			DressGirlRevamp component = ((Component)__instance).GetComponent<DressGirlRevamp>();
			if (((Object)(object)component) && ((EnemyAI)__instance).currentBehaviourStateIndex == 1)
			{
				Diversity.mls.LogDebug((object)"Girl spawning disk!");
				component.SpawnDiskServerRpc();
			}
		}
	}
}
