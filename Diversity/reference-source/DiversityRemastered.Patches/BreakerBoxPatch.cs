using DiversityRemastered.Monsters;
using GameNetcodeStuff;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Patches;

[HarmonyPatch(typeof(BreakerBox))]
internal class BreakerBoxPatch
{
	public static void SwitchBreaker(BreakerBox __instance)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		if (!Configuration.brakenAnger.Value || !Configuration.brakenRevamp.Value || !__instance.isPowerOn)
		{
			return;
		}
		BrakenRevamp[] array = Object.FindObjectsOfType<BrakenRevamp>();
		foreach (BrakenRevamp brakenRevamp in array)
		{
			PlayerControllerB[] allPlayerScripts = __instance.roundManager.playersManager.allPlayerScripts;
			float num = 100f;
			PlayerControllerB val = null;
			PlayerControllerB[] array2 = allPlayerScripts;
			foreach (PlayerControllerB val2 in array2)
			{
				if ((Object)(object)val2 != (Object)null && Vector3.Distance(((Component)__instance).gameObject.transform.position, ((Component)val2).gameObject.transform.position) < num)
				{
					num = Vector3.Distance(((Component)__instance).gameObject.transform.position, ((Component)val2).gameObject.transform.position);
					val = val2;
				}
			}
			if ((Object)(object)val != (Object)null)
			{
				Diversity.mls.LogDebug((object)("Closest player from breaker box is: " + ((Object)((Component)val).gameObject).name));
			}
			if (brakenRevamp.angerLevel < DiversityManager.angerMax && num < 7f)
			{
				brakenRevamp.angerLevel++;
			}
			if (((NetworkBehaviour)__instance).IsOwner && num < 7f)
			{
				brakenRevamp.CheckAnger(val);
			}
		}
	}
}
