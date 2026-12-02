using System;
using System.Collections;
using DiversityRemastered.Misc;
using DiversityRemastered.Monsters;
using DiversityRemastered.Player;
using GameNetcodeStuff;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Patches;

[HarmonyPatch(typeof(FlowermanAI))]
internal class FlowermanAIPatch
{
	[HarmonyPatch(typeof(FlowermanAI), "killAnimation")]
	[HarmonyPostfix]
	private static void killAnimation(FlowermanAI __instance)
	{
		if (!Configuration.brakenRevamp.Value || !((Object)(object)((EnemyAI)__instance).inSpecialAnimationWithPlayer != (Object)null))
		{
			return;
		}
		Transform val = ((Component)__instance).gameObject.transform.Find("CreatureSpeech");
		if (((Object)(object)val))
		{
			AudioSource component = ((Component)val).GetComponent<AudioSource>();
			BrakenRevamp component2 = ((Component)__instance).gameObject.GetComponent<BrakenRevamp>();
			if (((Object)(object)component2))
			{
				component2.TransmitWalkie(component.clip);
			}
		}
	}

	[HarmonyPatch(typeof(FlowermanAI), "OnCollideWithPlayer")]
	[HarmonyPrefix]
	private static void OnCollideWithPlayer(FlowermanAI __instance, Collider other)
	{
		if (!Configuration.brakenSpace.Value)
		{
			return;
		}
		if (Configuration.brakenSnatchCompatibility.Value)
		{
			((MonoBehaviour)__instance).StartCoroutine(WaitForBrackenToKill(__instance, other));
			return;
		}
		BrakenRevamp component = ((Component)__instance).gameObject.GetComponent<BrakenRevamp>();
		StartOfRoundRevamp component2 = ((Component)StartOfRound.Instance).gameObject.GetComponent<StartOfRoundRevamp>();
		PlayerControllerB val = ((EnemyAI)__instance).MeetsStandardPlayerCollisionConditions(other, false, true);
		if (!((Object)(object)val != (Object)null) || !((Object)(object)component) || component.kidnapped)
		{
			return;
		}
		component.kidnapped = true;
		if (!((Object)(object)component2))
		{
			return;
		}
		PlayerRevamp component3 = ((Component)val).gameObject.GetComponent<PlayerRevamp>();
		if ((Object)(object)component3 != (Object)null)
		{
			((MonoBehaviour)component3).StartCoroutine(component3.KidnapSequence(__instance));
			component2.KidnapServerRpc(val.playerClientId);
			if ((Object)(object)StartOfRound.Instance.localPlayerController == (Object)(object)val)
			{
				StartOfRound.Instance.allowLocalPlayerDeath = false;
			}
			component3.ToggleRadarDot(on: false);
			component.ResetAnimationServerRpc();
		}
	}

	public static IEnumerator WaitForBrackenToKill(FlowermanAI __instance, Collider other)
	{
		BrakenRevamp braken = ((Component)__instance).gameObject.GetComponent<BrakenRevamp>();
		StartOfRoundRevamp revamp = ((Component)StartOfRound.Instance).gameObject.GetComponent<StartOfRoundRevamp>();
		PlayerControllerB playerControllerB = ((EnemyAI)__instance).MeetsStandardPlayerCollisionConditions(other, false, true);
		if (!((Object)(object)playerControllerB != (Object)null))
		{
			yield break;
		}
		yield return (object)new WaitUntil((Func<bool>)(() => __instance.crackNeckAudio.isPlaying));
		if (!((Object)(object)braken) || braken.kidnapped)
		{
			yield break;
		}
		braken.kidnapped = true;
		if (((Object)(object)revamp))
		{
			PlayerRevamp pRevamp = ((Component)playerControllerB).gameObject.GetComponent<PlayerRevamp>();
			if ((Object)(object)pRevamp != (Object)null)
			{
				((MonoBehaviour)pRevamp).StartCoroutine(pRevamp.KidnapSequence(__instance));
				revamp.KidnapServerRpc(playerControllerB.playerClientId);
				StartOfRound.Instance.allowLocalPlayerDeath = false;
				pRevamp.ToggleRadarDot(on: false);
				braken.ResetAnimationServerRpc();
			}
		}
	}
}
