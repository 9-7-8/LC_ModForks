using DiversityRemastered.Monsters;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Patches;

[HarmonyPatch(typeof(CrawlerAI))]
internal class CrawlerAIPatch
{
	[HarmonyPatch(typeof(CrawlerAI), "HitEnemy")]
	[HarmonyPrefix]
	public static void Slow(CrawlerAI __instance)
	{
		if (Configuration.crawlerRevamp.Value)
		{
			CrawlerRevamp component = ((Component)__instance).GetComponent<CrawlerRevamp>();
			if (((Object)(object)component) && !component.onCooldown)
			{
				component.hasBeenhit = true;
				component.onCooldown = true;
				component.previousAgentSpeed = ((EnemyAI)__instance).agent.speed;
				component.previousAgentAcceleration = ((EnemyAI)__instance).agent.acceleration;
				component.currentAgentSpeed = ((EnemyAI)__instance).agent.speed;
				component.currentAgentAcceleration = ((EnemyAI)__instance).agent.acceleration;
			}
		}
	}
}
