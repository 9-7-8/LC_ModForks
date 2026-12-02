using DiversityRemastered.Monsters;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Patches;

[HarmonyPatch(typeof(LungProp))]
internal class LungPropPatch
{
	[HarmonyPatch(typeof(LungProp), "DisconnectFromMachinery")]
	[HarmonyPostfix]
	private static void DisconnectFromMachinery(LungProp __instance)
	{
		if (!Configuration.brakenRevamp.Value || !Configuration.apparatusAnger.Value)
		{
			return;
		}
		BrakenRevamp[] array = Object.FindObjectsOfType<BrakenRevamp>();
		foreach (BrakenRevamp brakenRevamp in array)
		{
			if ((Object)(object)((GrabbableObject)__instance).playerHeldBy != (Object)null)
			{
				brakenRevamp.angerLevel = DiversityManager.angerMax;
				brakenRevamp.CheckAnger(((GrabbableObject)__instance).playerHeldBy);
			}
		}
	}
}
