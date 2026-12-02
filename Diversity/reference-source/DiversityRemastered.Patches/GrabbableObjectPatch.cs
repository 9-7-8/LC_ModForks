using System.Linq;
using DiversityRemastered.Misc;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Patches;

[HarmonyPatch(typeof(GrabbableObject))]
internal class GrabbableObjectPatch
{
	private static float interval;

	[HarmonyPatch(typeof(GrabbableObject), "Update")]
	[HarmonyPrefix]
	private static void Update(GrabbableObject __instance)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		interval += Time.deltaTime;
		if (!(interval >= 0.25f))
		{
			return;
		}
		foreach (PullObjects item in DiversityManager.currentBlobs.ToList())
		{
			if ((Object)(object)item == (Object)null || (Object)(object)((Component)item).gameObject == (Object)null)
			{
				return;
			}
			float num = Vector3.Distance(((Component)__instance).transform.position, ((Component)item).transform.position);
			if (item.props.Contains(((Component)__instance).gameObject) && num > 1f)
			{
				item.props.Remove(((Component)__instance).gameObject);
			}
		}
		interval = 0f;
	}
}
