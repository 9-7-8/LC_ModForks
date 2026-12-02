using DiversityRemastered.Player;
using HarmonyLib;
using TMPro;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Patches;

[HarmonyPatch(typeof(ManualCameraRenderer))]
internal class ManualCameraRendererPatch
{
	[HarmonyPatch(typeof(ManualCameraRenderer), "MapCameraFocusOnPosition")]
	[HarmonyPostfix]
	private static void MapCameraFocusOnPosition(ManualCameraRenderer __instance)
	{
		if (!Configuration.brakenSpace.Value || !((Object)(object)__instance.targetedPlayer))
		{
			return;
		}
		PlayerRevamp component = ((Component)__instance.targetedPlayer).gameObject.GetComponent<PlayerRevamp>();
		if (!((Object)(object)component))
		{
			return;
		}
		if (component.kidnapped)
		{
			if (__instance.isScreenOn)
			{
				((Behaviour)StartOfRound.Instance.mapScreenPlayerName).enabled = false;
				__instance.mapCamera.cullingMask = LayerMask.GetMask(new string[1] { "MapRadar" });
				Transform val = ((TMP_Text)StartOfRound.Instance.mapScreenPlayerName).transform.parent.Find("ErrorText");
				if (((Object)(object)val))
				{
					((Component)val).gameObject.SetActive(true);
				}
			}
		}
		else if (__instance.isScreenOn)
		{
			((Behaviour)StartOfRound.Instance.mapScreenPlayerName).enabled = true;
			__instance.mapCamera.cullingMask = 16640;
			Transform val2 = ((TMP_Text)StartOfRound.Instance.mapScreenPlayerName).transform.parent.Find("ErrorText");
			if (((Object)(object)val2))
			{
				((Component)val2).gameObject.SetActive(false);
			}
		}
	}
}
