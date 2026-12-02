using System.Collections;
using HarmonyLib;
using LCCutscene;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Patches;

[HarmonyPatch(typeof(RoundManager))]
internal class RoundManagerPatch : MonoBehaviour
{
	[HarmonyPatch(typeof(RoundManager), "FinishGeneratingLevel")]
	[HarmonyPostfix]
	public static void FinishGeneratingLevel(RoundManager __instance)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Expected O, but got Unknown
		Vector3 startPos = default(Vector3);
		startPos = new(300f, -400f, 0f);
		Vector3 postition = default(Vector3);
		postition = new(600f, -400f, 0f);
		if (Configuration.brakenRevamp.Value && Configuration.brakenSpace.Value)
		{
			DiversityManager.GenerateRoom(StartOfRound.Instance.randomMapSeed, startPos, DiversityManager.testPrefab, DiversityManager.brackenRoomTiles, DiversityManager.start, DiversityManager.end, isTest: false);
		}
		if (Configuration.walker.Value)
		{
			DiversityManager.CreateStairs(DiversityManager.stairsPrefab, postition);
			DiversityManager.GenerateMaze();
		}
		GameObject gameObject = ((Component)StartOfRound.Instance.shipAnimator).gameObject;
		GameObject val;
		if ((Object)(object)gameObject.transform.Find("ShipCutscene") == (Object)null)
		{
			val = Object.Instantiate<GameObject>(ContentLoader.MainAssets.LoadAsset<GameObject>("Assets/custom/diversity/cutscenes/ShipCutscene.prefab"));
			val.transform.SetParent(gameObject.transform);
			val.transform.localPosition = Vector3.zero + Vector3.up * 5f;
			val.transform.localRotation = Quaternion.identity;
		}
		else
		{
			val = ((Component)gameObject.transform.Find("ShipCutscene")).gameObject;
		}
		Transform val2 = val.transform.Find("CutsceneCamera");
		Cutscene shipCutscene = new Cutscene(val2, 10f)
		{
			TransitionIn = (Transition)0,
			TransitionOut = (Transition)0,
			AllowPlayerDeath = true,
			AllowPlayerMovement = false
		};
		if (Configuration.shipCutscene.Value)
		{
			((MonoBehaviour)__instance).StartCoroutine(Delay(1.5f, shipCutscene));
		}
	}

	[HarmonyPatch(typeof(RoundManager), "FinishGeneratingNewLevelClientRpc")]
	[HarmonyPrefix]
	public static void FinishGeneratingNewLevelClientRpc(RoundManager __instance)
	{
		DiversityManager.SetupRound();
	}

	public static IEnumerator Delay(float time, Cutscene shipCutscene)
	{
		yield return (object)new WaitForSeconds(time);
		CutsceneManager.Instance.PlayScene(shipCutscene);
	}
}
