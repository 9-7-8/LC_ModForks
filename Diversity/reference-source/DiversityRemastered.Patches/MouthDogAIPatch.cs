using HarmonyLib;

namespace DiversityRemastered.Patches;

[HarmonyPatch(typeof(MouthDogAI))]
internal class MouthDogAIPatch
{
	[HarmonyPatch(typeof(MouthDogAI), "Start")]
	[HarmonyPrefix]
	private static void Start(MouthDogAI __instance)
	{
		DiversityManager.currentDogs.Add(__instance);
	}
}
