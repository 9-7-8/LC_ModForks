using DiversityRemastered.Monsters;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Patches;

[HarmonyPatch(typeof(SandSpiderAI))]
internal class SandSpiderAIPatch
{
	[HarmonyPatch(typeof(SandSpiderAI), "HitEnemy")]
	[HarmonyPrefix]
	public static void Slow(SandSpiderAI __instance)
	{
		SpiderRevamp component = ((Component)__instance).GetComponent<SpiderRevamp>();
		if (((Object)(object)component) && !component.onCooldown)
		{
			component.hasBeenhit = true;
			component.onCooldown = true;
			component.previousAgentSpeed = ((EnemyAI)__instance).agent.speed;
			component.previousSpiderSpeed = __instance.spiderSpeed;
			component.currentAgentSpeed = ((EnemyAI)__instance).agent.speed;
			component.currentSpiderSpeed = __instance.spiderSpeed;
		}
	}
}
