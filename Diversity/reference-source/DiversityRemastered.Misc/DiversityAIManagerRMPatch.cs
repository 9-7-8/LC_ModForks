using HarmonyLib;
using Unity.Netcode;

namespace DiversityRemastered.Misc;

[HarmonyPatch(typeof(RoundManager))]
public class DiversityAIManagerRMPatch
{
	[HarmonyPatch(typeof(RoundManager), "AdvanceHourAndSpawnNewBatchOfEnemies")]
	[HarmonyPrefix]
	private static void AdvanceHourAndSpawnNewBatchOfEnemies(RoundManager __instance)
	{
		Diversity.mls.LogDebug((object)("Plotting enemies: " + ((NetworkBehaviour)DiversityAIManager.Instance).IsServer + " " + GameNetworkManager.Instance.gameHasStarted));
		if (((NetworkBehaviour)DiversityAIManager.Instance).IsServer && GameNetworkManager.Instance.gameHasStarted)
		{
			DiversityAIManager.Instance.SpawnRandomEnemy();
		}
	}
}
