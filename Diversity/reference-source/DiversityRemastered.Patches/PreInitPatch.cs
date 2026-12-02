using GraphicsAPI;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;
using UnityEngine.Rendering.HighDefinition;

namespace DiversityRemastered.Patches;

[HarmonyPatch(typeof(PreInitSceneScript))]
public class PreInitPatch
{
	[HarmonyPatch(typeof(PreInitSceneScript), "Awake")]
	[HarmonyPrefix]
	private static void Awake()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		RenderPipelineSettings currentSettings = HDRPGraphicSettings.GetCurrentSettings();
		currentSettings.customBufferFormat = (RenderPipelineSettings.CustomBufferFormat)74;
		HDRPGraphicSettings.ApplySettings(currentSettings);
		Object.Instantiate<GameObject>(ContentLoader.extraAssets.LoadAsset<GameObject>("Assets/custom/diversity/extras/prefabs/DungeonGen.prefab"));
	}
}
