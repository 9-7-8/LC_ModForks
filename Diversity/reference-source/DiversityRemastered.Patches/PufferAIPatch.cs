using GameNetcodeStuff;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Patches;

[HarmonyPatch(typeof(PufferAI))]
internal class PufferAIPatch
{
	[HarmonyPatch(typeof(PufferAI), "AvoidClosestPlayer")]
	[HarmonyPrefix]
	private static void AvoidClosestPlayer(PufferAI __instance)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (!Configuration.pufferRevamp.Value)
		{
			return;
		}
		GrabbableObject currentlyHeldObject = __instance.closestSeenPlayer.currentlyHeldObject;
		GrabbableObject currentlyHeldObjectServer = __instance.closestSeenPlayer.currentlyHeldObjectServer;
		PlayerControllerB val = ((EnemyAI)__instance).CheckLineOfSightForClosestPlayer(45f, 20, 2, 0f);
		if (((Object)(object)val) && !(currentlyHeldObject is Shovel) && !(currentlyHeldObjectServer is Shovel) && !(currentlyHeldObject is ShotgunItem) && !(currentlyHeldObjectServer is ShotgunItem))
		{
			if (Vector3.Distance(((EnemyAI)__instance).eye.position, ((Component)val).transform.position) < 5f && !__instance.didPuffAnimation && __instance.timeSinceAlert > 1.5f)
			{
				__instance.didPuffAnimation = true;
				__instance.inPuffingAnimation = true;
				__instance.ShakeTailServerRpc();
			}
			else if (((Object)(object)((EnemyAI)__instance).CheckLineOfSightForPlayer(70f, 20, 2)) && ((NetworkBehaviour)__instance).IsOwner)
			{
				((EnemyAI)__instance).SwitchToBehaviourState(2);
			}
		}
	}
}
